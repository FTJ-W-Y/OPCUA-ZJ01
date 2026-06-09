/* ========================================================================
 * Copyright (c) 2005-2021 The OPC Foundation, Inc. All rights reserved.
 *
 * OPC Foundation MIT License 1.00
 * 
 * Permission is hereby granted, free of charge, to any person
 * obtaining a copy of this software and associated documentation
 * files (the "Software"), to deal in the Software without
 * restriction, including without limitation the rights to use,
 * copy, modify, merge, publish, distribute, sublicense, and/or sell
 * copies of the Software, and to permit persons to whom the
 * Software is furnished to do so, subject to the following
 * conditions:
 * 
 * The above copyright notice and this permission notice shall be
 * included in all copies or substantial portions of the Software.
 * THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND,
 * EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES
 * OF MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND
 * NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT
 * HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY,
 * WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING
 * FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR
 * OTHER DEALINGS IN THE SOFTWARE.
 *
 * The complete license agreement can be found here:
 * http://opcfoundation.org/License/MIT/1.00/
 * ======================================================================*/

using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading;
using Opc.Ua;
using Opc.Ua.Sample;
using Opc.Ua.Server;
using NetMQ.Sockets;
using NetMQ;
using BakingDataLib;

namespace Oven
{
    /// <summary>
    /// The factory class to create the oven node manager.
    /// </summary>
    public class OvenNodeManagerFactory : INodeManagerFactory
    {
        /// <inheritdoc/>
        public INodeManager Create(IServerInternal server, ApplicationConfiguration configuration)
        {
            return new OvenNodeManager(server, configuration, NamespacesUris.ToArray());
        }

        /// <inheritdoc/>
        public StringCollection NamespacesUris
        {
            get
            {
                var nameSpaces = new StringCollection {
                    Namespaces.Oven,
                    Namespaces.Oven + "Instance"
                };
                return nameSpaces;
            }
        }
    }

    /// <summary>
    /// A node manager for the oven exposed by the server.
    /// </summary>
    public class OvenNodeManager : NodeManager
    {
        #region Constructors
        /// <summary>
        /// Initializes the node manager.
        /// </summary>
        public OvenNodeManager(
            IServerInternal server,
            ApplicationConfiguration configuration,
            string[] namespaceUris)
        :
            base(server)
        {
            NamespaceUris = namespaceUris;

            m_typeNamespaceIndex = Server.NamespaceUris.GetIndexOrAppend(namespaceUris[0]);
            m_namespaceIndex = Server.NamespaceUris.GetIndexOrAppend(namespaceUris[1]);

            AddEncodeableNodeManagerTypes(typeof(OvenNodeManager).Assembly, typeof(OvenNodeManager).Namespace);

            m_lastUsedId = 0;
            m_ovens = new List<OvenState>();
            m_offloads = new List<OffloadState>();
            m_onloads = new List<OnloadState>();
            m_transfers = new List<TransferState>();
            //创建数据更新定时器
            ConnectHost();
            m_bakingData = null;
            m_dataUpdateTimer = new Timer(DoDataUpdate, null, 100, 100);
        }
        #endregion

        #region INodeIdFactory Members
        /// <summary>
        /// Creates the NodeId for the specified node.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="node">The node.</param>
        /// <returns>The new NodeId.</returns>
        public override NodeId New(ISystemContext context, NodeState node)
        {
            uint id = Utils.IncrementIdentifier(ref m_lastUsedId);
            return new NodeId(id, m_namespaceIndex);
        }
        #endregion

        #region INodeManager Members
        /// <summary>
        /// Does any initialization required before the address space can be used.
        /// </summary>
        /// <remarks>
        /// The externalReferences is an out parameter that allows the node manager to link to nodes
        /// in other node managers. For example, the 'Objects' node is managed by the CoreNodeManager and
        /// should have a reference to the root folder node(s) exposed by this node manager.
        /// </remarks>
        public override void CreateAddressSpace(IDictionary<NodeId, IList<IReference>> externalReferences)
        {
            lock (Lock)
            {
                base.CreateAddressSpace(externalReferences);
                // create ovens
                for(int i = 1; i <= 14; i++)
                {
                    CreateOven(SystemContext, i);
                }
                // create onload
                CreateOnload(SystemContext, 1);
                // create offload
                CreateOffload(SystemContext, 1);
                // create transfer
                CreateTransfer(SystemContext, 1);
            }
        }

        /// <summary>
        /// Creates a oven and adds it to the address space.
        /// </summary>
        /// <param name="context">The context to use.</param>
        /// <param name="unitNumber">The unit number for the oven.</param>
        private void CreateOven(SystemContext context, int unitNumber)
        {
            OvenState oven = new OvenState(null);

            string name = Utils.Format("Oven #{0:00}", unitNumber);

            oven.Create(
                context,
                null,
                new QualifiedName(name, m_namespaceIndex),
                null,
                true);

            NodeState folder = FindPredefinedNode(
                ExpandedNodeId.ToNodeId(ObjectIds.Baking, Server.NamespaceUris),
                typeof(NodeState));

            folder.AddReference(Opc.Ua.ReferenceTypeIds.Organizes, false, oven.NodeId);
            oven.AddReference(Opc.Ua.ReferenceTypeIds.Organizes, true, folder.NodeId);

            //string unitLabel = Utils.Format("{0}0", unitNumber);
            //UpdateDisplayName(oven.InputPipe, unitLabel);
            //UpdateDisplayName(oven.Drum, unitLabel);
            //UpdateDisplayName(oven.OutputPipe, unitLabel);
            //UpdateDisplayName(oven.LevelController, unitLabel);
            //UpdateDisplayName(oven.FlowController, unitLabel);
            //UpdateDisplayName(oven.CustomController, unitLabel);

            m_ovens.Add(oven);

            AddPredefinedNode(context, oven);

            #region // simulation
            // Autostart oven simulation state machine
            MethodState start = oven.Simulation.Start;
            IList<Variant> inputArguments = new List<Variant>();
            IList<Variant> outputArguments = new List<Variant>();
            List<ServiceResult> errors = new List<ServiceResult>();
            start.Call(context, oven.NodeId, inputArguments, errors, outputArguments);
            #endregion
        }

        /// <summary>
        /// Creates a onload and adds it to the address space.
        /// </summary>
        /// <param name="context">The context to use.</param>
        /// <param name="unitNumber">The unit number for the oven.</param>
        private void CreateOnload(SystemContext context, int unitNumber)
        {
            OnloadState onload = new OnloadState(null);

            //string name = Utils.Format("Onload #{0:00}", unitNumber);
            string name = Utils.Format("Onload");

            onload.Create(
                context,
                null,
                new QualifiedName(name, m_namespaceIndex),
                null,
                true);

            NodeState folder = FindPredefinedNode(
                ExpandedNodeId.ToNodeId(ObjectIds.Baking, Server.NamespaceUris),
                typeof(NodeState));

            folder.AddReference(Opc.Ua.ReferenceTypeIds.Organizes, false, onload.NodeId);
            onload.AddReference(Opc.Ua.ReferenceTypeIds.Organizes, true, folder.NodeId);

            m_onloads.Add(onload);

            AddPredefinedNode(context, onload);

            #region // simulation
            // Autostart oven simulation state machine
            MethodState start = onload.Simulation.Start;
            IList<Variant> inputArguments = new List<Variant>();
            IList<Variant> outputArguments = new List<Variant>();
            List<ServiceResult> errors = new List<ServiceResult>();
            start.Call(context, onload.NodeId, inputArguments, errors, outputArguments);
            #endregion
        }

        /// <summary>
        /// Creates a offload and adds it to the address space.
        /// </summary>
        /// <param name="context">The context to use.</param>
        /// <param name="unitNumber">The unit number for the oven.</param>
        private void CreateOffload(SystemContext context, int unitNumber)
        {
            OffloadState offload = new OffloadState(null);

            //string name = Utils.Format("Offload #{0:00}", unitNumber);
            string name = Utils.Format("Offload");

            offload.Create(
                context,
                null,
                new QualifiedName(name, m_namespaceIndex),
                null,
                true);

            NodeState folder = FindPredefinedNode(
                ExpandedNodeId.ToNodeId(ObjectIds.Baking, Server.NamespaceUris),
                typeof(NodeState));

            folder.AddReference(Opc.Ua.ReferenceTypeIds.Organizes, false, offload.NodeId);
            offload.AddReference(Opc.Ua.ReferenceTypeIds.Organizes, true, folder.NodeId);

            m_offloads.Add(offload);

            AddPredefinedNode(context, offload);

            #region // simulation
            // Autostart oven simulation state machine
            MethodState start = offload.Simulation.Start;
            IList<Variant> inputArguments = new List<Variant>();
            IList<Variant> outputArguments = new List<Variant>();
            List<ServiceResult> errors = new List<ServiceResult>();
            start.Call(context, offload.NodeId, inputArguments, errors, outputArguments);
            #endregion
        }

        /// <summary>
        /// Creates a transfer and adds it to the address space.
        /// </summary>
        /// <param name="context">The context to use.</param>
        /// <param name="unitNumber">The unit number for the oven.</param>
        private void CreateTransfer(SystemContext context, int unitNumber)
        {
            TransferState transfer = new TransferState(null);

            //string name = Utils.Format("Transfer #{0:00}", unitNumber);
            string name = Utils.Format("Transfer");

            transfer.Create(
                context,
                null,
                new QualifiedName(name, m_namespaceIndex),
                null,
                true);

            NodeState folder = FindPredefinedNode(
                ExpandedNodeId.ToNodeId(ObjectIds.Baking, Server.NamespaceUris),
                typeof(NodeState));

            folder.AddReference(Opc.Ua.ReferenceTypeIds.Organizes, false, transfer.NodeId);
            transfer.AddReference(Opc.Ua.ReferenceTypeIds.Organizes, true, folder.NodeId);

            m_transfers.Add(transfer);

            AddPredefinedNode(context, transfer);

            #region // simulation
            // Autostart oven simulation state machine
            MethodState start = transfer.Simulation.Start;
            IList<Variant> inputArguments = new List<Variant>();
            IList<Variant> outputArguments = new List<Variant>();
            List<ServiceResult> errors = new List<ServiceResult>();
            start.Call(context, transfer.NodeId, inputArguments, errors, outputArguments);
            #endregion
        }

        /// <summary>
        /// Updates the display name for an instance with the unit label name.
        /// </summary>
        /// <param name="instance">The instance to update.</param>
        /// <param name="unitLabel">The label to apply.</param>
        /// <remarks>This method assumes the DisplayName has the form NameX001 where X0 is the unit label placeholder.</remarks>
        private static void UpdateDisplayName(BaseInstanceState instance, string unitLabel)
        {
            LocalizedText displayName = instance.DisplayName;

            if (displayName != null)
            {
                string text = displayName.Text;

                if (text != null)
                {
                    text = text.Replace("X0", unitLabel);
                }

                displayName = new LocalizedText(displayName.Locale, text);
            }

            instance.DisplayName = displayName;
        }

        /// <summary>
        /// Loads a node set from a file or resource and addes them to the set of predefined nodes.
        /// </summary>
        protected override NodeStateCollection LoadPredefinedNodes(ISystemContext context)
        {
            NodeStateCollection predefinedNodes = new NodeStateCollection();
            predefinedNodes.LoadFromBinaryResource(context, "Servers.Oven.Oven.PredefinedNodes.uanodes", this.GetType().GetTypeInfo().Assembly, true);
            return predefinedNodes;
        }

        /// <summary>
        /// Replaces the generic node with a node specific to the model.
        /// </summary>
        protected override NodeState AddBehaviourToPredefinedNode(ISystemContext context, NodeState predefinedNode)
        {
            BaseObjectState passiveNode = predefinedNode as BaseObjectState;

            if (passiveNode == null)
            {
                return predefinedNode;
            }

            NodeId typeId = passiveNode.TypeDefinitionId;

            if (!IsNodeIdInNamespace(typeId) || typeId.IdType != IdType.Numeric)
            {
                return predefinedNode;
            }

            switch ((uint)typeId.Identifier)
            {
                case ObjectTypes.OvenType:
                {
                    if (passiveNode is OvenState)
                    {
                        break;
                    }

                    OvenState activeNode = new OvenState(passiveNode.Parent);
                    activeNode.Create(context, passiveNode);

                    // replace the node in the parent.
                    if (passiveNode.Parent != null)
                    {
                        passiveNode.Parent.ReplaceChild(context, activeNode);
                    }
                    #region // simulation
                    // Autostart oven simulation state machine
                    MethodState start = activeNode.Simulation.Start;
                    IList<Variant> inputArguments = new List<Variant>();
                    IList<Variant> outputArguments = new List<Variant>();
                    List<ServiceResult> errors = new List<ServiceResult>();
                    start.Call(context, activeNode.NodeId, inputArguments, errors, outputArguments);
                    #endregion
                    return activeNode;
                }
            }

            return predefinedNode;
        }

        /// <summary>
        /// Does any processing after a monitored item is created.
        /// </summary>
        protected override void OnCreateMonitoredItem(
            ISystemContext systemContext,
            MonitoredItemCreateRequest itemToCreate,
            MonitoredNode monitoredNode,
            DataChangeMonitoredItem monitoredItem)
        {
            // TBD
        }

        /// <summary>
        /// Does any processing after a monitored item is created.
        /// </summary>
        protected override void OnModifyMonitoredItem(
            ISystemContext systemContext,
            MonitoredItemModifyRequest itemToModify,
            MonitoredNode monitoredNode,
            DataChangeMonitoredItem monitoredItem,
            double previousSamplingInterval)
        {
            // TBD
        }

        /// <summary>
        /// Does any processing after a monitored item is deleted.
        /// </summary>
        protected override void OnDeleteMonitoredItem(
            ISystemContext systemContext,
            MonitoredNode monitoredNode,
            DataChangeMonitoredItem monitoredItem)
        {
            // TBD
        }

        /// <summary>
        /// Does any processing after a monitored item is created.
        /// </summary>
        protected override void OnSetMonitoringMode(
            ISystemContext systemContext,
            MonitoredNode monitoredNode,
            DataChangeMonitoredItem monitoredItem,
            MonitoringMode previousMode,
            MonitoringMode currentMode)
        {
            // TBD
        }
        #endregion

        private bool ConnectHost()
        {
            m_subscriber = new SubscriberSocket();
            m_subscriber.Options.ReceiveHighWatermark = 1000;
            m_subscriber.Options.TcpKeepalive = true;
            m_subscriber.Connect("tcp://localhost:12345");
            m_subscriber.Subscribe("");
            return true;
        }

        private bool DisconnectHost()
        {
            m_subscriber.Dispose();
            return true;
        }

        private bool Reconnect()
        {
            if(!DisconnectHost())
            {
                return false;
            }
            return ConnectHost();
        }

        /// <summary>
        /// Get PLC data from host
        /// </summary>
        private bool GetPlcData()
        {
            byte[] data;
            bool more;

            try
            {
                //此处需要增加超时重连机制
                do
                {
                    m_subscriber.TryReceiveFrameBytes(out data, out more);
                    if (data != null)
                    {
                        //数据解析
                        m_bakingData = BakingData.Deserialize(data, data.Length) as BakingData;
                    }
                } while (more);
            }
            catch(Exception ex)
            {
                Console.WriteLine("{0}", ex.Message);
                Reconnect();
                return false;
            }
            return true;
        }

        private void UpdateCavityData(CavityData cavityData, int index, OvenState ovenState)
        {
            CavityState cavityState;
            switch (index)
            {
                case 0:
                    cavityState = ovenState.Cavity1;
                    break;
                case 1:
                    cavityState = ovenState.Cavity2;
                    break;
                case 2:
                    cavityState = ovenState.Cavity3;
                    break;
                case 3:
                    cavityState = ovenState.Cavity4;
                    break;
                case 4:
                    cavityState = ovenState.Cavity5;
                    break;
                default:
                    cavityState = ovenState.Cavity1;
                    break;
            }
            //data
            cavityState.Data.vacuum.Value = cavityData.vacuum;
            cavityState.Data.currentTemp.Value = cavityData.palletData[0].currentTemp;
            cavityState.Data.patrolTemp.Value = cavityData.palletData[0].patrolTemp;
            cavityState.Data.runningTime.Value = cavityData.runningTime;
            //params
            cavityState.Params.cycleBlowPressure.Value = cavityData.cavityParam.cycleBlowPressure;
            cavityState.Params.cycleBlowTime.Value = cavityData.cavityParam.cycleBlowTime;
            cavityState.Params.cycleHoldTime.Value = cavityData.cavityParam.cycleHoldTime;
            cavityState.Params.cycleInterval.Value = cavityData.cavityParam.cycleInterval;
            cavityState.Params.cycleTimes.Value = cavityData.cavityParam.cycleTimes;
            cavityState.Params.maxTemp.Value = cavityData.cavityParam.maxTemp;
            cavityState.Params.minTemp.Value = cavityData.cavityParam.minTemp;
            cavityState.Params.preheatBlowPressure.Value = cavityData.cavityParam.preheatBlowPressure;
            cavityState.Params.preheatPumpTime.Value = cavityData.cavityParam.preheatPumpTime;
            cavityState.Params.preheatTime.Value = cavityData.cavityParam.preheatTime;
            cavityState.Params.setTemp.Value = cavityData.cavityParam.setTemp;
            cavityState.Params.vacuumA.Value = cavityData.cavityParam.vacuumA;
            cavityState.Params.vacuumB.Value = cavityData.cavityParam.vacuumB;
            cavityState.Params.vacuumBreakerPressure.Value = cavityData.cavityParam.vacuumBreakerPressure;
            cavityState.Params.vacuumBreakerTime.Value = cavityData.cavityParam.vacuumBreakerTime;
            cavityState.Params.vacuumHoldTime.Value = cavityData.cavityParam.vacuumHoldTime;
            cavityState.Params.vacuumPumpTimeA.Value = cavityData.cavityParam.vacuumPumpTimeA;
            cavityState.Params.vacuumPumpTimeB.Value = cavityData.cavityParam.vacuumPumpTimeB;
            //state
            cavityState.State.doorState.Value = (ushort)cavityData.doorState;
            cavityState.State.dwellState.Value = (ushort)cavityData.dwellState;
            cavityState.State.plateHeaterState.Value = (ushort)cavityData.plateHeaterState;
            cavityState.State.state.Value = (ushort)cavityData.state;
            cavityState.State.vacuumBreakerState.Value = (ushort)cavityData.vacuumBreakerState;
            //alarm
            cavityState.Alarm.doorAlarm.Value = cavityData.doorAlarm;
            cavityState.Alarm.leftMechTempAlarm.Value = cavityData.leftMechTempAlarm;
            cavityState.Alarm.leftPlateDetectAlarm.Value = cavityData.leftPlateDetectAlarm;
            cavityState.Alarm.rightMechTempAlarm.Value = cavityData.rightMechTempAlarm;
            cavityState.Alarm.rightPlateDetectAlarm.Value = cavityData.rightPlateDetectAlarm;
            cavityState.Alarm.vacuumAlarm.Value = cavityData.vacuumAlarm;
            cavityState.Alarm.vacuumBreakerAlarm.Value = cavityData.vacuumBreakerAlarm;
            cavityState.Alarm.vacuumGauge1Alarm.Value = cavityData.vacuumGauge1Alarm;
            //alram data
            cavityState.AlarmData.leftTempAlarm.Value = cavityData.leftTempAlarm;
            cavityState.AlarmData.rightTempAlarm.Value = cavityData.rightTempAlarm;
            cavityState.AlarmData.vacuumAlarmValue.Value = cavityData.vacuumAlarmValue;
        }

        private void UpdateOnloadData(OnloadData onloadData, OnloadState onloadState)
        {
            //state
            onloadState.State.state.Value = onloadData.state;
            onloadState.State.plat1PlateState.Value = onloadData.platPlateState[0];
            onloadState.State.plat2PlateState.Value = onloadData.platPlateState[1];
            onloadState.State.plat3PlateState.Value = onloadData.platPlateState[2];
            onloadState.State.plat1PlateBatNum.Value = onloadData.platPlateBatNum[0];
            onloadState.State.plat2PlateBatNum.Value = onloadData.platPlateBatNum[1];
            onloadState.State.plat3PlateBatNum.Value = onloadData.platPlateBatNum[2];
            onloadState.State.robotSafeState.Value = onloadData.robotSafeState;
            onloadState.State.bufPlat1State.Value = onloadData.bufPlatState[0];
            onloadState.State.bufPlat2State.Value = onloadData.bufPlatState[1];
            onloadState.State.bufPlat3State.Value = onloadData.bufPlatState[2];
            onloadState.State.bufPlat4State.Value = onloadData.bufPlatState[3];
            onloadState.State.bufPlat5State.Value = onloadData.bufPlatState[4];
            //alarm
            onloadState.Alarm.scanner1Alarm.Value = onloadData.scannerAlarm[0];
            onloadState.Alarm.scanner2Alarm.Value = onloadData.scannerAlarm[1];
            onloadState.Alarm.plateScannerAlarm.Value = onloadData.plateScannerAlarm;
            onloadState.Alarm.robotAlarm.Value = onloadData.robotAlarm;
        }

        private void UpdateOffloadData(OffloadData offloadData, OffloadState offloadState)
        {
            //state
            offloadState.State.state.Value = offloadData.state;
            offloadState.State.plat1PlateState.Value = offloadData.platPlateState[0];
            offloadState.State.plat2PlateState.Value = offloadData.platPlateState[1];
            offloadState.State.plat1PlateBatNum.Value = offloadData.platPlateBatNum[0];
            offloadState.State.plat2PlateBatNum.Value = offloadData.platPlateBatNum[1];
            offloadState.State.robotSafeState.Value = offloadData.robotSafeState;
            //alarm
            offloadState.Alarm.fingerAlarm.Value = offloadData.fingerAlarm;
            offloadState.Alarm.fingerCommAlarm.Value = offloadData.fingerCommAlarm;
            offloadState.Alarm.plat1Alarm.Value = offloadData.platAlarm[0];
            offloadState.Alarm.plat2Alarm.Value = offloadData.platAlarm[1];
        }

        private void UpdateTransferData(TransferData transferData, TransferState transferState)
        {
            //state
            transferState.State.state.Value = transferData.state;
            transferState.State.robotSafeState.Value = transferData.robotState;
            //alarm
            transferState.Alarm.robotAlarm.Value = transferData.robotAlarm;
            transferState.Alarm.robotCommAlarm.Value = transferData.robotCommAlarm;
        }

        /// <summary>
        /// Updates the oven data.
        /// </summary>
        private void DoDataUpdate(object state)
        {
            //获取数据
            GetPlcData();
            try
            {
                if (m_bakingData == null)
                {
                    return;
                }
                //更新炉子数据
                int ovenNum = (m_ovens.Count > m_bakingData.OvenDataList.Count) ? m_bakingData.OvenDataList.Count : m_ovens.Count;
                for (int i = 0; i < ovenNum; i++)
                {
                    OvenState ovenState = m_ovens[i];
                    OvenData ovenData = m_bakingData.OvenDataList[i];
                    for (int j = 0; j < ovenData.cavityData.Count; j++)
                    {
                        UpdateCavityData(ovenData.cavityData[j], j, ovenState);
                    }
                }
                //更新上料数据
                UpdateOnloadData(m_bakingData.OnloadData, m_onloads[0]);
                //更新下料数据
                UpdateOffloadData(m_bakingData.OffloadData, m_offloads[0]);
                //更新调度数据
                UpdateTransferData(m_bakingData.TransferData, m_transfers[0]);
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }

        #region Private Fields
        private ushort m_namespaceIndex;
        private ushort m_typeNamespaceIndex;
        private long m_lastUsedId;
        private List<OvenState> m_ovens;
        private List<OnloadState> m_onloads;
        private List<OffloadState> m_offloads;
        private List<TransferState> m_transfers;
        private Timer m_dataUpdateTimer;
        private SubscriberSocket m_subscriber;
        private BakingData m_bakingData;
        #endregion
    }
}
