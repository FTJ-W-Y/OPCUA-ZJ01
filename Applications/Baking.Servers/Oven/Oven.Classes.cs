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
using System.Text;
using System.Xml;
using System.Runtime.Serialization;
using Opc.Ua;

namespace Oven
{
    #region BakingStateMachineState Class
    #if (!OPCUA_EXCLUDE_BakingStateMachineState)
    /// <remarks />
    /// <exclude />
    [System.CodeDom.Compiler.GeneratedCodeAttribute("Opc.Ua.ModelCompiler", "1.0.0.0")]
    public partial class BakingStateMachineState : ProgramStateMachineState
    {
        #region Constructors
        /// <remarks />
        public BakingStateMachineState(NodeState parent) : base(parent)
        {
        }

        /// <remarks />
        protected override NodeId GetDefaultTypeDefinitionId(NamespaceTable namespaceUris)
        {
            return Opc.Ua.NodeId.Create(Oven.ObjectTypes.BakingStateMachineType, Oven.Namespaces.Oven, namespaceUris);
        }

        #if (!OPCUA_EXCLUDE_InitializationStrings)
        /// <remarks />
        protected override void Initialize(ISystemContext context)
        {
            base.Initialize(context);
            Initialize(context, InitializationString);
            InitializeOptionalChildren(context);
        }

        /// <remarks />
        protected override void Initialize(ISystemContext context, NodeState source)
        {
            InitializeOptionalChildren(context);
            base.Initialize(context, source);
        }

        /// <remarks />
        protected override void InitializeOptionalChildren(ISystemContext context)
        {
            base.InitializeOptionalChildren(context);
        }

        #region Initialization String
        private const string InitializationString =
           "AQAAABoAAABodHRwOi8vb3BjLXVhLm9yZy9VQS9PdmVuL/////8EYIACAQAAAAEAHgAAAEJha2luZ1N0" +
           "YXRlTWFjaGluZVR5cGVJbnN0YW5jZQEBAQABAQEAAQAAAP////8LAAAAFWCJCgIAAAAAAAwAAABDdXJy" +
           "ZW50U3RhdGUBAQIAAC8BAMgKAgAAAAAV/////wEB/////wIAAAAVYIkKAgAAAAAAAgAAAElkAQEDAAAu" +
           "AEQDAAAAABH/////AQH/////AAAAABVgiQoCAAAAAAAGAAAATnVtYmVyAQEFAAAuAEQFAAAAAAf/////" +
           "AQH/////AAAAABVgiQoCAAAAAAAOAAAATGFzdFRyYW5zaXRpb24BAQcAAC8BAM8KBwAAAAAV/////wEB" +
           "/////wMAAAAVYIkKAgAAAAAAAgAAAElkAQEIAAAuAEQIAAAAABH/////AQH/////AAAAABVgiQoCAAAA" +
           "AAAGAAAATnVtYmVyAQEKAAAuAEQKAAAAAAf/////AQH/////AAAAABVgiQoCAAAAAAAOAAAAVHJhbnNp" +
           "dGlvblRpbWUBAQsAAC4ARAsAAAABACYB/////wEB/////wAAAAAVYIkKAgAAAAAACQAAAERlbGV0YWJs" +
           "ZQEBEAAALgBEEAAAAAAB/////wEB/////wAAAAAVYIkKAgAAAAAACgAAAEF1dG9EZWxldGUBAREAAC4A" +
           "RBEAAAAAAf////8BAf////8AAAAAFWCJCgIAAAAAAAwAAABSZWN5Y2xlQ291bnQBARIAAC4ARBIAAAAA" +
           "Bv////8BAf////8AAAAAJGGCCgQAAAABAAUAAABTdGFydAEBPgADAAAAAEsAAABDYXVzZXMgdGhlIFBy" +
           "b2dyYW0gdG8gdHJhbnNpdGlvbiBmcm9tIHRoZSBSZWFkeSBzdGF0ZSB0byB0aGUgUnVubmluZyBzdGF0" +
           "ZS4ALwEAegk+AAAAAQEBAAAAADUBAQEuAAAAAAAkYYIKBAAAAAEABwAAAFN1c3BlbmQBAT8AAwAAAABP" +
           "AAAAQ2F1c2VzIHRoZSBQcm9ncmFtIHRvIHRyYW5zaXRpb24gZnJvbSB0aGUgUnVubmluZyBzdGF0ZSB0" +
           "byB0aGUgU3VzcGVuZGVkIHN0YXRlLgAvAQB7CT8AAAABAQEAAAAANQEBATQAAAAAACRhggoEAAAAAQAG" +
           "AAAAUmVzdW1lAQFAAAMAAAAATwAAAENhdXNlcyB0aGUgUHJvZ3JhbSB0byB0cmFuc2l0aW9uIGZyb20g" +
           "dGhlIFN1c3BlbmRlZCBzdGF0ZSB0byB0aGUgUnVubmluZyBzdGF0ZS4ALwEAfAlAAAAAAQEBAAAAADUB" +
           "AQE2AAAAAAAkYYIKBAAAAAEABAAAAEhhbHQBAUEAAwAAAABgAAAAQ2F1c2VzIHRoZSBQcm9ncmFtIHRv" +
           "IHRyYW5zaXRpb24gZnJvbSB0aGUgUmVhZHksIFJ1bm5pbmcgb3IgU3VzcGVuZGVkIHN0YXRlIHRvIHRo" +
           "ZSBIYWx0ZWQgc3RhdGUuAC8BAH0JQQAAAAEBAwAAAAA1AQEBMAAANQEBATgAADUBAQE8AAAAAAAkYYIK" +
           "BAAAAAEABQAAAFJlc2V0AQFCAAMAAAAASgAAAENhdXNlcyB0aGUgUHJvZ3JhbSB0byB0cmFuc2l0aW9u" +
           "IGZyb20gdGhlIEhhbHRlZCBzdGF0ZSB0byB0aGUgUmVhZHkgc3RhdGUuAC8BAH4JQgAAAAEBAQAAAAA1" +
           "AQEBLAAAAAAANWCJCgIAAAABAAoAAABVcGRhdGVSYXRlAQFDAAMAAAAAJgAAAFRoZSByYXRlIGF0IHdo" +
           "aWNoIHRoZSBzaW11bGF0aW9uIHJ1bnMuAC4AREMAAAAAB/////8DA/////8AAAAA";
        #endregion
        #endif
        #endregion

        #region Public Properties
        /// <remarks />
        public PropertyState<uint> UpdateRate
        {
            get
            {
                return m_updateRate;
            }

            set
            {
                if (!Object.ReferenceEquals(m_updateRate, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_updateRate = value;
            }
        }

        /// <remarks />
        public MethodState Start
        {
            get
            {
                return m_startMethod;
            }

            set
            {
                if (!Object.ReferenceEquals(m_startMethod, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_startMethod = value;
            }
        }

        /// <remarks />
        public MethodState Suspend
        {
            get
            {
                return m_suspendMethod;
            }

            set
            {
                if (!Object.ReferenceEquals(m_suspendMethod, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_suspendMethod = value;
            }
        }

        /// <remarks />
        public MethodState Resume
        {
            get
            {
                return m_resumeMethod;
            }

            set
            {
                if (!Object.ReferenceEquals(m_resumeMethod, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_resumeMethod = value;
            }
        }

        /// <remarks />
        public MethodState Halt
        {
            get
            {
                return m_haltMethod;
            }

            set
            {
                if (!Object.ReferenceEquals(m_haltMethod, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_haltMethod = value;
            }
        }

        /// <remarks />
        public MethodState Reset
        {
            get
            {
                return m_resetMethod;
            }

            set
            {
                if (!Object.ReferenceEquals(m_resetMethod, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_resetMethod = value;
            }
        }
        #endregion

        #region Overridden Methods
        /// <remarks />
        public override void GetChildren(
            ISystemContext context,
            IList<BaseInstanceState> children)
        {
            if (m_updateRate != null)
            {
                children.Add(m_updateRate);
            }

            if (m_startMethod != null)
            {
                children.Add(m_startMethod);
            }

            if (m_suspendMethod != null)
            {
                children.Add(m_suspendMethod);
            }

            if (m_resumeMethod != null)
            {
                children.Add(m_resumeMethod);
            }

            if (m_haltMethod != null)
            {
                children.Add(m_haltMethod);
            }

            if (m_resetMethod != null)
            {
                children.Add(m_resetMethod);
            }

            base.GetChildren(context, children);
        }
            
        /// <remarks />
        protected override BaseInstanceState FindChild(
            ISystemContext context,
            QualifiedName browseName,
            bool createOrReplace,
            BaseInstanceState replacement)
        {
            if (QualifiedName.IsNull(browseName))
            {
                return null;
            }

            BaseInstanceState instance = null;

            switch (browseName.Name)
            {
                case Oven.BrowseNames.UpdateRate:
                {
                    if (createOrReplace)
                    {
                        if (UpdateRate == null)
                        {
                            if (replacement == null)
                            {
                                UpdateRate = new PropertyState<uint>(this);
                            }
                            else
                            {
                                UpdateRate = (PropertyState<uint>)replacement;
                            }
                        }
                    }

                    instance = UpdateRate;
                    break;
                }

                case Oven.BrowseNames.Start:
                {
                    if (createOrReplace)
                    {
                        if (Start == null)
                        {
                            if (replacement == null)
                            {
                                Start = new MethodState(this);
                            }
                            else
                            {
                                Start = (MethodState)replacement;
                            }
                        }
                    }

                    instance = Start;
                    break;
                }

                case Oven.BrowseNames.Suspend:
                {
                    if (createOrReplace)
                    {
                        if (Suspend == null)
                        {
                            if (replacement == null)
                            {
                                Suspend = new MethodState(this);
                            }
                            else
                            {
                                Suspend = (MethodState)replacement;
                            }
                        }
                    }

                    instance = Suspend;
                    break;
                }

                case Oven.BrowseNames.Resume:
                {
                    if (createOrReplace)
                    {
                        if (Resume == null)
                        {
                            if (replacement == null)
                            {
                                Resume = new MethodState(this);
                            }
                            else
                            {
                                Resume = (MethodState)replacement;
                            }
                        }
                    }

                    instance = Resume;
                    break;
                }

                case Oven.BrowseNames.Halt:
                {
                    if (createOrReplace)
                    {
                        if (Halt == null)
                        {
                            if (replacement == null)
                            {
                                Halt = new MethodState(this);
                            }
                            else
                            {
                                Halt = (MethodState)replacement;
                            }
                        }
                    }

                    instance = Halt;
                    break;
                }

                case Oven.BrowseNames.Reset:
                {
                    if (createOrReplace)
                    {
                        if (Reset == null)
                        {
                            if (replacement == null)
                            {
                                Reset = new MethodState(this);
                            }
                            else
                            {
                                Reset = (MethodState)replacement;
                            }
                        }
                    }

                    instance = Reset;
                    break;
                }
            }

            if (instance != null)
            {
                return instance;
            }

            return base.FindChild(context, browseName, createOrReplace, replacement);
        }
        #endregion

        #region Private Fields
        private PropertyState<uint> m_updateRate;
        private MethodState m_startMethod;
        private MethodState m_suspendMethod;
        private MethodState m_resumeMethod;
        private MethodState m_haltMethod;
        private MethodState m_resetMethod;
        #endregion
    }
    #endif
    #endregion

    #region CavityStateState Class
    #if (!OPCUA_EXCLUDE_CavityStateState)
    /// <remarks />
    /// <exclude />
    [System.CodeDom.Compiler.GeneratedCodeAttribute("Opc.Ua.ModelCompiler", "1.0.0.0")]
    public partial class CavityStateState : BaseObjectState
    {
        #region Constructors
        /// <remarks />
        public CavityStateState(NodeState parent) : base(parent)
        {
        }

        /// <remarks />
        protected override NodeId GetDefaultTypeDefinitionId(NamespaceTable namespaceUris)
        {
            return Opc.Ua.NodeId.Create(Oven.ObjectTypes.CavityStateType, Oven.Namespaces.Oven, namespaceUris);
        }

        #if (!OPCUA_EXCLUDE_InitializationStrings)
        /// <remarks />
        protected override void Initialize(ISystemContext context)
        {
            base.Initialize(context);
            Initialize(context, InitializationString);
            InitializeOptionalChildren(context);
        }

        /// <remarks />
        protected override void Initialize(ISystemContext context, NodeState source)
        {
            InitializeOptionalChildren(context);
            base.Initialize(context, source);
        }

        /// <remarks />
        protected override void InitializeOptionalChildren(ISystemContext context)
        {
            base.InitializeOptionalChildren(context);
        }

        #region Initialization String
        private const string InitializationString =
           "AQAAABoAAABodHRwOi8vb3BjLXVhLm9yZy9VQS9PdmVuL/////8EYIACAQAAAAEAFwAAAENhdml0eVN0" +
           "YXRlVHlwZUluc3RhbmNlAQFEAAEBRABEAAAA/////wUAAAAVYIkKAgAAAAEACQAAAGRvb3JTdGF0ZQEB" +
           "RQAALgBERQAAAAAF/////wEB/////wAAAAAVYIkKAgAAAAEACgAAAGR3ZWxsU3RhdGUBAUYAAC4AREYA" +
           "AAAABf////8BAf////8AAAAAFWCJCgIAAAABABAAAABwbGF0ZUhlYXRlclN0YXRlAQFHAAAuAERHAAAA" +
           "AAX/////AQH/////AAAAABVgiQoCAAAAAQAFAAAAc3RhdGUBAUgAAC4AREgAAAAABf////8BAf////8A" +
           "AAAAFWCJCgIAAAABABIAAAB2YWN1dW1CcmVha2VyU3RhdGUBAUkAAC4AREkAAAAABf////8BAf////8A" +
           "AAAA";
        #endregion
        #endif
        #endregion

        #region Public Properties
        /// <remarks />
        public PropertyState<ushort> doorState
        {
            get
            {
                return m_doorState;
            }

            set
            {
                if (!Object.ReferenceEquals(m_doorState, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_doorState = value;
            }
        }

        /// <remarks />
        public PropertyState<ushort> dwellState
        {
            get
            {
                return m_dwellState;
            }

            set
            {
                if (!Object.ReferenceEquals(m_dwellState, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_dwellState = value;
            }
        }

        /// <remarks />
        public PropertyState<ushort> plateHeaterState
        {
            get
            {
                return m_plateHeaterState;
            }

            set
            {
                if (!Object.ReferenceEquals(m_plateHeaterState, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_plateHeaterState = value;
            }
        }

        /// <remarks />
        public PropertyState<ushort> state
        {
            get
            {
                return m_state;
            }

            set
            {
                if (!Object.ReferenceEquals(m_state, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_state = value;
            }
        }

        /// <remarks />
        public PropertyState<ushort> vacuumBreakerState
        {
            get
            {
                return m_vacuumBreakerState;
            }

            set
            {
                if (!Object.ReferenceEquals(m_vacuumBreakerState, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_vacuumBreakerState = value;
            }
        }
        #endregion

        #region Overridden Methods
        /// <remarks />
        public override void GetChildren(
            ISystemContext context,
            IList<BaseInstanceState> children)
        {
            if (m_doorState != null)
            {
                children.Add(m_doorState);
            }

            if (m_dwellState != null)
            {
                children.Add(m_dwellState);
            }

            if (m_plateHeaterState != null)
            {
                children.Add(m_plateHeaterState);
            }

            if (m_state != null)
            {
                children.Add(m_state);
            }

            if (m_vacuumBreakerState != null)
            {
                children.Add(m_vacuumBreakerState);
            }

            base.GetChildren(context, children);
        }
            
        /// <remarks />
        protected override BaseInstanceState FindChild(
            ISystemContext context,
            QualifiedName browseName,
            bool createOrReplace,
            BaseInstanceState replacement)
        {
            if (QualifiedName.IsNull(browseName))
            {
                return null;
            }

            BaseInstanceState instance = null;

            switch (browseName.Name)
            {
                case Oven.BrowseNames.doorState:
                {
                    if (createOrReplace)
                    {
                        if (doorState == null)
                        {
                            if (replacement == null)
                            {
                                doorState = new PropertyState<ushort>(this);
                            }
                            else
                            {
                                doorState = (PropertyState<ushort>)replacement;
                            }
                        }
                    }

                    instance = doorState;
                    break;
                }

                case Oven.BrowseNames.dwellState:
                {
                    if (createOrReplace)
                    {
                        if (dwellState == null)
                        {
                            if (replacement == null)
                            {
                                dwellState = new PropertyState<ushort>(this);
                            }
                            else
                            {
                                dwellState = (PropertyState<ushort>)replacement;
                            }
                        }
                    }

                    instance = dwellState;
                    break;
                }

                case Oven.BrowseNames.plateHeaterState:
                {
                    if (createOrReplace)
                    {
                        if (plateHeaterState == null)
                        {
                            if (replacement == null)
                            {
                                plateHeaterState = new PropertyState<ushort>(this);
                            }
                            else
                            {
                                plateHeaterState = (PropertyState<ushort>)replacement;
                            }
                        }
                    }

                    instance = plateHeaterState;
                    break;
                }

                case Oven.BrowseNames.state:
                {
                    if (createOrReplace)
                    {
                        if (state == null)
                        {
                            if (replacement == null)
                            {
                                state = new PropertyState<ushort>(this);
                            }
                            else
                            {
                                state = (PropertyState<ushort>)replacement;
                            }
                        }
                    }

                    instance = state;
                    break;
                }

                case Oven.BrowseNames.vacuumBreakerState:
                {
                    if (createOrReplace)
                    {
                        if (vacuumBreakerState == null)
                        {
                            if (replacement == null)
                            {
                                vacuumBreakerState = new PropertyState<ushort>(this);
                            }
                            else
                            {
                                vacuumBreakerState = (PropertyState<ushort>)replacement;
                            }
                        }
                    }

                    instance = vacuumBreakerState;
                    break;
                }
            }

            if (instance != null)
            {
                return instance;
            }

            return base.FindChild(context, browseName, createOrReplace, replacement);
        }
        #endregion

        #region Private Fields
        private PropertyState<ushort> m_doorState;
        private PropertyState<ushort> m_dwellState;
        private PropertyState<ushort> m_plateHeaterState;
        private PropertyState<ushort> m_state;
        private PropertyState<ushort> m_vacuumBreakerState;
        #endregion
    }
    #endif
    #endregion

    #region CavityParamState Class
    #if (!OPCUA_EXCLUDE_CavityParamState)
    /// <remarks />
    /// <exclude />
    [System.CodeDom.Compiler.GeneratedCodeAttribute("Opc.Ua.ModelCompiler", "1.0.0.0")]
    public partial class CavityParamState : BaseObjectState
    {
        #region Constructors
        /// <remarks />
        public CavityParamState(NodeState parent) : base(parent)
        {
        }

        /// <remarks />
        protected override NodeId GetDefaultTypeDefinitionId(NamespaceTable namespaceUris)
        {
            return Opc.Ua.NodeId.Create(Oven.ObjectTypes.CavityParamType, Oven.Namespaces.Oven, namespaceUris);
        }

        #if (!OPCUA_EXCLUDE_InitializationStrings)
        /// <remarks />
        protected override void Initialize(ISystemContext context)
        {
            base.Initialize(context);
            Initialize(context, InitializationString);
            InitializeOptionalChildren(context);
        }

        /// <remarks />
        protected override void Initialize(ISystemContext context, NodeState source)
        {
            InitializeOptionalChildren(context);
            base.Initialize(context, source);
        }

        /// <remarks />
        protected override void InitializeOptionalChildren(ISystemContext context)
        {
            base.InitializeOptionalChildren(context);
        }

        #region Initialization String
        private const string InitializationString =
           "AQAAABoAAABodHRwOi8vb3BjLXVhLm9yZy9VQS9PdmVuL/////8EYIACAQAAAAEAFwAAAENhdml0eVBh" +
           "cmFtVHlwZUluc3RhbmNlAQFKAAEBSgBKAAAA/////xIAAAAVYIkKAgAAAAEAEQAAAGN5Y2xlQmxvd1By" +
           "ZXNzdXJlAQFLAAAuAERLAAAAAAf/////AQH/////AAAAABVgiQoCAAAAAQANAAAAY3ljbGVCbG93VGlt" +
           "ZQEBTAAALgBETAAAAAAH/////wEB/////wAAAAAVYIkKAgAAAAEADQAAAGN5Y2xlSG9sZFRpbWUBAU0A" +
           "AC4ARE0AAAAAB/////8BAf////8AAAAAFWCJCgIAAAABAA0AAABjeWNsZUludGVydmFsAQFOAAAuAERO" +
           "AAAAAAf/////AQH/////AAAAABVgiQoCAAAAAQAKAAAAY3ljbGVUaW1lcwEBTwAALgBETwAAAAAH////" +
           "/wEB/////wAAAAAVYIkKAgAAAAEABwAAAG1heFRlbXABAVAAAC4ARFAAAAAAC/////8BAf////8AAAAA" +
           "FWCJCgIAAAABAAcAAABtaW5UZW1wAQFRAAAuAERRAAAAAAv/////AQH/////AAAAABVgiQoCAAAAAQAT" +
           "AAAAcHJlaGVhdEJsb3dQcmVzc3VyZQEBUgAALgBEUgAAAAAH/////wEB/////wAAAAAVYIkKAgAAAAEA" +
           "DwAAAHByZWhlYXRQdW1wVGltZQEBUwAALgBEUwAAAAAH/////wEB/////wAAAAAVYIkKAgAAAAEACwAA" +
           "AHByZWhlYXRUaW1lAQFUAAAuAERUAAAAAAf/////AQH/////AAAAABVgiQoCAAAAAQAHAAAAc2V0VGVt" +
           "cAEBVQAALgBEVQAAAAAL/////wEB/////wAAAAAVYIkKAgAAAAEABwAAAHZhY3V1bUEBAVYAAC4ARFYA" +
           "AAAAB/////8BAf////8AAAAAFWCJCgIAAAABAAcAAAB2YWN1dW1CAQFXAAAuAERXAAAAAAf/////AQH/" +
           "////AAAAABVgiQoCAAAAAQAVAAAAdmFjdXVtQnJlYWtlclByZXNzdXJlAQFYAAAuAERYAAAAAAf/////" +
           "AQH/////AAAAABVgiQoCAAAAAQARAAAAdmFjdXVtQnJlYWtlclRpbWUBAVkAAC4ARFkAAAAAB/////8B" +
           "Af////8AAAAAFWCJCgIAAAABAA4AAAB2YWN1dW1Ib2xkVGltZQEBWgAALgBEWgAAAAAH/////wEB////" +
           "/wAAAAAVYIkKAgAAAAEADwAAAHZhY3V1bVB1bXBUaW1lQQEBWwAALgBEWwAAAAAH/////wEB/////wAA" +
           "AAAVYIkKAgAAAAEADwAAAHZhY3V1bVB1bXBUaW1lQgEBXAAALgBEXAAAAAAH/////wEB/////wAAAAA=";
        #endregion
        #endif
        #endregion

        #region Public Properties
        /// <remarks />
        public PropertyState<uint> cycleBlowPressure
        {
            get
            {
                return m_cycleBlowPressure;
            }

            set
            {
                if (!Object.ReferenceEquals(m_cycleBlowPressure, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_cycleBlowPressure = value;
            }
        }

        /// <remarks />
        public PropertyState<uint> cycleBlowTime
        {
            get
            {
                return m_cycleBlowTime;
            }

            set
            {
                if (!Object.ReferenceEquals(m_cycleBlowTime, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_cycleBlowTime = value;
            }
        }

        /// <remarks />
        public PropertyState<uint> cycleHoldTime
        {
            get
            {
                return m_cycleHoldTime;
            }

            set
            {
                if (!Object.ReferenceEquals(m_cycleHoldTime, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_cycleHoldTime = value;
            }
        }

        /// <remarks />
        public PropertyState<uint> cycleInterval
        {
            get
            {
                return m_cycleInterval;
            }

            set
            {
                if (!Object.ReferenceEquals(m_cycleInterval, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_cycleInterval = value;
            }
        }

        /// <remarks />
        public PropertyState<uint> cycleTimes
        {
            get
            {
                return m_cycleTimes;
            }

            set
            {
                if (!Object.ReferenceEquals(m_cycleTimes, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_cycleTimes = value;
            }
        }

        /// <remarks />
        public PropertyState<double> maxTemp
        {
            get
            {
                return m_maxTemp;
            }

            set
            {
                if (!Object.ReferenceEquals(m_maxTemp, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_maxTemp = value;
            }
        }

        /// <remarks />
        public PropertyState<double> minTemp
        {
            get
            {
                return m_minTemp;
            }

            set
            {
                if (!Object.ReferenceEquals(m_minTemp, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_minTemp = value;
            }
        }

        /// <remarks />
        public PropertyState<uint> preheatBlowPressure
        {
            get
            {
                return m_preheatBlowPressure;
            }

            set
            {
                if (!Object.ReferenceEquals(m_preheatBlowPressure, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_preheatBlowPressure = value;
            }
        }

        /// <remarks />
        public PropertyState<uint> preheatPumpTime
        {
            get
            {
                return m_preheatPumpTime;
            }

            set
            {
                if (!Object.ReferenceEquals(m_preheatPumpTime, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_preheatPumpTime = value;
            }
        }

        /// <remarks />
        public PropertyState<uint> preheatTime
        {
            get
            {
                return m_preheatTime;
            }

            set
            {
                if (!Object.ReferenceEquals(m_preheatTime, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_preheatTime = value;
            }
        }

        /// <remarks />
        public PropertyState<double> setTemp
        {
            get
            {
                return m_setTemp;
            }

            set
            {
                if (!Object.ReferenceEquals(m_setTemp, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_setTemp = value;
            }
        }

        /// <remarks />
        public PropertyState<uint> vacuumA
        {
            get
            {
                return m_vacuumA;
            }

            set
            {
                if (!Object.ReferenceEquals(m_vacuumA, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_vacuumA = value;
            }
        }

        /// <remarks />
        public PropertyState<uint> vacuumB
        {
            get
            {
                return m_vacuumB;
            }

            set
            {
                if (!Object.ReferenceEquals(m_vacuumB, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_vacuumB = value;
            }
        }

        /// <remarks />
        public PropertyState<uint> vacuumBreakerPressure
        {
            get
            {
                return m_vacuumBreakerPressure;
            }

            set
            {
                if (!Object.ReferenceEquals(m_vacuumBreakerPressure, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_vacuumBreakerPressure = value;
            }
        }

        /// <remarks />
        public PropertyState<uint> vacuumBreakerTime
        {
            get
            {
                return m_vacuumBreakerTime;
            }

            set
            {
                if (!Object.ReferenceEquals(m_vacuumBreakerTime, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_vacuumBreakerTime = value;
            }
        }

        /// <remarks />
        public PropertyState<uint> vacuumHoldTime
        {
            get
            {
                return m_vacuumHoldTime;
            }

            set
            {
                if (!Object.ReferenceEquals(m_vacuumHoldTime, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_vacuumHoldTime = value;
            }
        }

        /// <remarks />
        public PropertyState<uint> vacuumPumpTimeA
        {
            get
            {
                return m_vacuumPumpTimeA;
            }

            set
            {
                if (!Object.ReferenceEquals(m_vacuumPumpTimeA, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_vacuumPumpTimeA = value;
            }
        }

        /// <remarks />
        public PropertyState<uint> vacuumPumpTimeB
        {
            get
            {
                return m_vacuumPumpTimeB;
            }

            set
            {
                if (!Object.ReferenceEquals(m_vacuumPumpTimeB, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_vacuumPumpTimeB = value;
            }
        }
        #endregion

        #region Overridden Methods
        /// <remarks />
        public override void GetChildren(
            ISystemContext context,
            IList<BaseInstanceState> children)
        {
            if (m_cycleBlowPressure != null)
            {
                children.Add(m_cycleBlowPressure);
            }

            if (m_cycleBlowTime != null)
            {
                children.Add(m_cycleBlowTime);
            }

            if (m_cycleHoldTime != null)
            {
                children.Add(m_cycleHoldTime);
            }

            if (m_cycleInterval != null)
            {
                children.Add(m_cycleInterval);
            }

            if (m_cycleTimes != null)
            {
                children.Add(m_cycleTimes);
            }

            if (m_maxTemp != null)
            {
                children.Add(m_maxTemp);
            }

            if (m_minTemp != null)
            {
                children.Add(m_minTemp);
            }

            if (m_preheatBlowPressure != null)
            {
                children.Add(m_preheatBlowPressure);
            }

            if (m_preheatPumpTime != null)
            {
                children.Add(m_preheatPumpTime);
            }

            if (m_preheatTime != null)
            {
                children.Add(m_preheatTime);
            }

            if (m_setTemp != null)
            {
                children.Add(m_setTemp);
            }

            if (m_vacuumA != null)
            {
                children.Add(m_vacuumA);
            }

            if (m_vacuumB != null)
            {
                children.Add(m_vacuumB);
            }

            if (m_vacuumBreakerPressure != null)
            {
                children.Add(m_vacuumBreakerPressure);
            }

            if (m_vacuumBreakerTime != null)
            {
                children.Add(m_vacuumBreakerTime);
            }

            if (m_vacuumHoldTime != null)
            {
                children.Add(m_vacuumHoldTime);
            }

            if (m_vacuumPumpTimeA != null)
            {
                children.Add(m_vacuumPumpTimeA);
            }

            if (m_vacuumPumpTimeB != null)
            {
                children.Add(m_vacuumPumpTimeB);
            }

            base.GetChildren(context, children);
        }
            
        /// <remarks />
        protected override BaseInstanceState FindChild(
            ISystemContext context,
            QualifiedName browseName,
            bool createOrReplace,
            BaseInstanceState replacement)
        {
            if (QualifiedName.IsNull(browseName))
            {
                return null;
            }

            BaseInstanceState instance = null;

            switch (browseName.Name)
            {
                case Oven.BrowseNames.cycleBlowPressure:
                {
                    if (createOrReplace)
                    {
                        if (cycleBlowPressure == null)
                        {
                            if (replacement == null)
                            {
                                cycleBlowPressure = new PropertyState<uint>(this);
                            }
                            else
                            {
                                cycleBlowPressure = (PropertyState<uint>)replacement;
                            }
                        }
                    }

                    instance = cycleBlowPressure;
                    break;
                }

                case Oven.BrowseNames.cycleBlowTime:
                {
                    if (createOrReplace)
                    {
                        if (cycleBlowTime == null)
                        {
                            if (replacement == null)
                            {
                                cycleBlowTime = new PropertyState<uint>(this);
                            }
                            else
                            {
                                cycleBlowTime = (PropertyState<uint>)replacement;
                            }
                        }
                    }

                    instance = cycleBlowTime;
                    break;
                }

                case Oven.BrowseNames.cycleHoldTime:
                {
                    if (createOrReplace)
                    {
                        if (cycleHoldTime == null)
                        {
                            if (replacement == null)
                            {
                                cycleHoldTime = new PropertyState<uint>(this);
                            }
                            else
                            {
                                cycleHoldTime = (PropertyState<uint>)replacement;
                            }
                        }
                    }

                    instance = cycleHoldTime;
                    break;
                }

                case Oven.BrowseNames.cycleInterval:
                {
                    if (createOrReplace)
                    {
                        if (cycleInterval == null)
                        {
                            if (replacement == null)
                            {
                                cycleInterval = new PropertyState<uint>(this);
                            }
                            else
                            {
                                cycleInterval = (PropertyState<uint>)replacement;
                            }
                        }
                    }

                    instance = cycleInterval;
                    break;
                }

                case Oven.BrowseNames.cycleTimes:
                {
                    if (createOrReplace)
                    {
                        if (cycleTimes == null)
                        {
                            if (replacement == null)
                            {
                                cycleTimes = new PropertyState<uint>(this);
                            }
                            else
                            {
                                cycleTimes = (PropertyState<uint>)replacement;
                            }
                        }
                    }

                    instance = cycleTimes;
                    break;
                }

                case Oven.BrowseNames.maxTemp:
                {
                    if (createOrReplace)
                    {
                        if (maxTemp == null)
                        {
                            if (replacement == null)
                            {
                                maxTemp = new PropertyState<double>(this);
                            }
                            else
                            {
                                maxTemp = (PropertyState<double>)replacement;
                            }
                        }
                    }

                    instance = maxTemp;
                    break;
                }

                case Oven.BrowseNames.minTemp:
                {
                    if (createOrReplace)
                    {
                        if (minTemp == null)
                        {
                            if (replacement == null)
                            {
                                minTemp = new PropertyState<double>(this);
                            }
                            else
                            {
                                minTemp = (PropertyState<double>)replacement;
                            }
                        }
                    }

                    instance = minTemp;
                    break;
                }

                case Oven.BrowseNames.preheatBlowPressure:
                {
                    if (createOrReplace)
                    {
                        if (preheatBlowPressure == null)
                        {
                            if (replacement == null)
                            {
                                preheatBlowPressure = new PropertyState<uint>(this);
                            }
                            else
                            {
                                preheatBlowPressure = (PropertyState<uint>)replacement;
                            }
                        }
                    }

                    instance = preheatBlowPressure;
                    break;
                }

                case Oven.BrowseNames.preheatPumpTime:
                {
                    if (createOrReplace)
                    {
                        if (preheatPumpTime == null)
                        {
                            if (replacement == null)
                            {
                                preheatPumpTime = new PropertyState<uint>(this);
                            }
                            else
                            {
                                preheatPumpTime = (PropertyState<uint>)replacement;
                            }
                        }
                    }

                    instance = preheatPumpTime;
                    break;
                }

                case Oven.BrowseNames.preheatTime:
                {
                    if (createOrReplace)
                    {
                        if (preheatTime == null)
                        {
                            if (replacement == null)
                            {
                                preheatTime = new PropertyState<uint>(this);
                            }
                            else
                            {
                                preheatTime = (PropertyState<uint>)replacement;
                            }
                        }
                    }

                    instance = preheatTime;
                    break;
                }

                case Oven.BrowseNames.setTemp:
                {
                    if (createOrReplace)
                    {
                        if (setTemp == null)
                        {
                            if (replacement == null)
                            {
                                setTemp = new PropertyState<double>(this);
                            }
                            else
                            {
                                setTemp = (PropertyState<double>)replacement;
                            }
                        }
                    }

                    instance = setTemp;
                    break;
                }

                case Oven.BrowseNames.vacuumA:
                {
                    if (createOrReplace)
                    {
                        if (vacuumA == null)
                        {
                            if (replacement == null)
                            {
                                vacuumA = new PropertyState<uint>(this);
                            }
                            else
                            {
                                vacuumA = (PropertyState<uint>)replacement;
                            }
                        }
                    }

                    instance = vacuumA;
                    break;
                }

                case Oven.BrowseNames.vacuumB:
                {
                    if (createOrReplace)
                    {
                        if (vacuumB == null)
                        {
                            if (replacement == null)
                            {
                                vacuumB = new PropertyState<uint>(this);
                            }
                            else
                            {
                                vacuumB = (PropertyState<uint>)replacement;
                            }
                        }
                    }

                    instance = vacuumB;
                    break;
                }

                case Oven.BrowseNames.vacuumBreakerPressure:
                {
                    if (createOrReplace)
                    {
                        if (vacuumBreakerPressure == null)
                        {
                            if (replacement == null)
                            {
                                vacuumBreakerPressure = new PropertyState<uint>(this);
                            }
                            else
                            {
                                vacuumBreakerPressure = (PropertyState<uint>)replacement;
                            }
                        }
                    }

                    instance = vacuumBreakerPressure;
                    break;
                }

                case Oven.BrowseNames.vacuumBreakerTime:
                {
                    if (createOrReplace)
                    {
                        if (vacuumBreakerTime == null)
                        {
                            if (replacement == null)
                            {
                                vacuumBreakerTime = new PropertyState<uint>(this);
                            }
                            else
                            {
                                vacuumBreakerTime = (PropertyState<uint>)replacement;
                            }
                        }
                    }

                    instance = vacuumBreakerTime;
                    break;
                }

                case Oven.BrowseNames.vacuumHoldTime:
                {
                    if (createOrReplace)
                    {
                        if (vacuumHoldTime == null)
                        {
                            if (replacement == null)
                            {
                                vacuumHoldTime = new PropertyState<uint>(this);
                            }
                            else
                            {
                                vacuumHoldTime = (PropertyState<uint>)replacement;
                            }
                        }
                    }

                    instance = vacuumHoldTime;
                    break;
                }

                case Oven.BrowseNames.vacuumPumpTimeA:
                {
                    if (createOrReplace)
                    {
                        if (vacuumPumpTimeA == null)
                        {
                            if (replacement == null)
                            {
                                vacuumPumpTimeA = new PropertyState<uint>(this);
                            }
                            else
                            {
                                vacuumPumpTimeA = (PropertyState<uint>)replacement;
                            }
                        }
                    }

                    instance = vacuumPumpTimeA;
                    break;
                }

                case Oven.BrowseNames.vacuumPumpTimeB:
                {
                    if (createOrReplace)
                    {
                        if (vacuumPumpTimeB == null)
                        {
                            if (replacement == null)
                            {
                                vacuumPumpTimeB = new PropertyState<uint>(this);
                            }
                            else
                            {
                                vacuumPumpTimeB = (PropertyState<uint>)replacement;
                            }
                        }
                    }

                    instance = vacuumPumpTimeB;
                    break;
                }
            }

            if (instance != null)
            {
                return instance;
            }

            return base.FindChild(context, browseName, createOrReplace, replacement);
        }
        #endregion

        #region Private Fields
        private PropertyState<uint> m_cycleBlowPressure;
        private PropertyState<uint> m_cycleBlowTime;
        private PropertyState<uint> m_cycleHoldTime;
        private PropertyState<uint> m_cycleInterval;
        private PropertyState<uint> m_cycleTimes;
        private PropertyState<double> m_maxTemp;
        private PropertyState<double> m_minTemp;
        private PropertyState<uint> m_preheatBlowPressure;
        private PropertyState<uint> m_preheatPumpTime;
        private PropertyState<uint> m_preheatTime;
        private PropertyState<double> m_setTemp;
        private PropertyState<uint> m_vacuumA;
        private PropertyState<uint> m_vacuumB;
        private PropertyState<uint> m_vacuumBreakerPressure;
        private PropertyState<uint> m_vacuumBreakerTime;
        private PropertyState<uint> m_vacuumHoldTime;
        private PropertyState<uint> m_vacuumPumpTimeA;
        private PropertyState<uint> m_vacuumPumpTimeB;
        #endregion
    }
    #endif
    #endregion

    #region CavityDataState Class
    #if (!OPCUA_EXCLUDE_CavityDataState)
    /// <remarks />
    /// <exclude />
    [System.CodeDom.Compiler.GeneratedCodeAttribute("Opc.Ua.ModelCompiler", "1.0.0.0")]
    public partial class CavityDataState : BaseObjectState
    {
        #region Constructors
        /// <remarks />
        public CavityDataState(NodeState parent) : base(parent)
        {
        }

        /// <remarks />
        protected override NodeId GetDefaultTypeDefinitionId(NamespaceTable namespaceUris)
        {
            return Opc.Ua.NodeId.Create(Oven.ObjectTypes.CavityDataType, Oven.Namespaces.Oven, namespaceUris);
        }

        #if (!OPCUA_EXCLUDE_InitializationStrings)
        /// <remarks />
        protected override void Initialize(ISystemContext context)
        {
            base.Initialize(context);
            Initialize(context, InitializationString);
            InitializeOptionalChildren(context);
        }

        /// <remarks />
        protected override void Initialize(ISystemContext context, NodeState source)
        {
            InitializeOptionalChildren(context);
            base.Initialize(context, source);
        }

        /// <remarks />
        protected override void InitializeOptionalChildren(ISystemContext context)
        {
            base.InitializeOptionalChildren(context);
        }

        #region Initialization String
        private const string InitializationString =
           "AQAAABoAAABodHRwOi8vb3BjLXVhLm9yZy9VQS9PdmVuL/////8EYIACAQAAAAEAFgAAAENhdml0eURh" +
           "dGFUeXBlSW5zdGFuY2UBAV0AAQFdAF0AAAD/////BAAAABVgiQoCAAAAAQALAAAAY3VycmVudFRlbXAB" +
           "AV4AAC4ARF4AAAAAC/////8BAf////8AAAAAFWCJCgIAAAABAAoAAABwYXRyb2xUZW1wAQFfAAAuAERf" +
           "AAAAAAv/////AQH/////AAAAABVgiQoCAAAAAQALAAAAcnVubmluZ1RpbWUBAWAAAC4ARGAAAAAAB///" +
           "//8BAf////8AAAAAFWCJCgIAAAABAAYAAAB2YWN1dW0BAWEAAC4ARGEAAAAAB/////8BAf////8AAAAA";
        #endregion
        #endif
        #endregion

        #region Public Properties
        /// <remarks />
        public PropertyState<double> currentTemp
        {
            get
            {
                return m_currentTemp;
            }

            set
            {
                if (!Object.ReferenceEquals(m_currentTemp, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_currentTemp = value;
            }
        }

        /// <remarks />
        public PropertyState<double> patrolTemp
        {
            get
            {
                return m_patrolTemp;
            }

            set
            {
                if (!Object.ReferenceEquals(m_patrolTemp, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_patrolTemp = value;
            }
        }

        /// <remarks />
        public PropertyState<uint> runningTime
        {
            get
            {
                return m_runningTime;
            }

            set
            {
                if (!Object.ReferenceEquals(m_runningTime, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_runningTime = value;
            }
        }

        /// <remarks />
        public PropertyState<uint> vacuum
        {
            get
            {
                return m_vacuum;
            }

            set
            {
                if (!Object.ReferenceEquals(m_vacuum, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_vacuum = value;
            }
        }
        #endregion

        #region Overridden Methods
        /// <remarks />
        public override void GetChildren(
            ISystemContext context,
            IList<BaseInstanceState> children)
        {
            if (m_currentTemp != null)
            {
                children.Add(m_currentTemp);
            }

            if (m_patrolTemp != null)
            {
                children.Add(m_patrolTemp);
            }

            if (m_runningTime != null)
            {
                children.Add(m_runningTime);
            }

            if (m_vacuum != null)
            {
                children.Add(m_vacuum);
            }

            base.GetChildren(context, children);
        }
            
        /// <remarks />
        protected override BaseInstanceState FindChild(
            ISystemContext context,
            QualifiedName browseName,
            bool createOrReplace,
            BaseInstanceState replacement)
        {
            if (QualifiedName.IsNull(browseName))
            {
                return null;
            }

            BaseInstanceState instance = null;

            switch (browseName.Name)
            {
                case Oven.BrowseNames.currentTemp:
                {
                    if (createOrReplace)
                    {
                        if (currentTemp == null)
                        {
                            if (replacement == null)
                            {
                                currentTemp = new PropertyState<double>(this);
                            }
                            else
                            {
                                currentTemp = (PropertyState<double>)replacement;
                            }
                        }
                    }

                    instance = currentTemp;
                    break;
                }

                case Oven.BrowseNames.patrolTemp:
                {
                    if (createOrReplace)
                    {
                        if (patrolTemp == null)
                        {
                            if (replacement == null)
                            {
                                patrolTemp = new PropertyState<double>(this);
                            }
                            else
                            {
                                patrolTemp = (PropertyState<double>)replacement;
                            }
                        }
                    }

                    instance = patrolTemp;
                    break;
                }

                case Oven.BrowseNames.runningTime:
                {
                    if (createOrReplace)
                    {
                        if (runningTime == null)
                        {
                            if (replacement == null)
                            {
                                runningTime = new PropertyState<uint>(this);
                            }
                            else
                            {
                                runningTime = (PropertyState<uint>)replacement;
                            }
                        }
                    }

                    instance = runningTime;
                    break;
                }

                case Oven.BrowseNames.vacuum:
                {
                    if (createOrReplace)
                    {
                        if (vacuum == null)
                        {
                            if (replacement == null)
                            {
                                vacuum = new PropertyState<uint>(this);
                            }
                            else
                            {
                                vacuum = (PropertyState<uint>)replacement;
                            }
                        }
                    }

                    instance = vacuum;
                    break;
                }
            }

            if (instance != null)
            {
                return instance;
            }

            return base.FindChild(context, browseName, createOrReplace, replacement);
        }
        #endregion

        #region Private Fields
        private PropertyState<double> m_currentTemp;
        private PropertyState<double> m_patrolTemp;
        private PropertyState<uint> m_runningTime;
        private PropertyState<uint> m_vacuum;
        #endregion
    }
    #endif
    #endregion

    #region CavityAlarmDataState Class
    #if (!OPCUA_EXCLUDE_CavityAlarmDataState)
    /// <remarks />
    /// <exclude />
    [System.CodeDom.Compiler.GeneratedCodeAttribute("Opc.Ua.ModelCompiler", "1.0.0.0")]
    public partial class CavityAlarmDataState : BaseObjectState
    {
        #region Constructors
        /// <remarks />
        public CavityAlarmDataState(NodeState parent) : base(parent)
        {
        }

        /// <remarks />
        protected override NodeId GetDefaultTypeDefinitionId(NamespaceTable namespaceUris)
        {
            return Opc.Ua.NodeId.Create(Oven.ObjectTypes.CavityAlarmDataType, Oven.Namespaces.Oven, namespaceUris);
        }

        #if (!OPCUA_EXCLUDE_InitializationStrings)
        /// <remarks />
        protected override void Initialize(ISystemContext context)
        {
            base.Initialize(context);
            Initialize(context, InitializationString);
            InitializeOptionalChildren(context);
        }

        /// <remarks />
        protected override void Initialize(ISystemContext context, NodeState source)
        {
            InitializeOptionalChildren(context);
            base.Initialize(context, source);
        }

        /// <remarks />
        protected override void InitializeOptionalChildren(ISystemContext context)
        {
            base.InitializeOptionalChildren(context);
        }

        #region Initialization String
        private const string InitializationString =
           "AQAAABoAAABodHRwOi8vb3BjLXVhLm9yZy9VQS9PdmVuL/////8EYIACAQAAAAEAGwAAAENhdml0eUFs" +
           "YXJtRGF0YVR5cGVJbnN0YW5jZQEBYgABAWIAYgAAAP////8DAAAAFWCJCgIAAAABAA0AAABsZWZ0VGVt" +
           "cEFsYXJtAQFjAAAuAERjAAAAAAv/////AQH/////AAAAABVgiQoCAAAAAQAOAAAAcmlnaHRUZW1wQWxh" +
           "cm0BAWQAAC4ARGQAAAAAC/////8BAf////8AAAAAFWCJCgIAAAABABAAAAB2YWN1dW1BbGFybVZhbHVl" +
           "AQFlAAAuAERlAAAAAAv/////AQH/////AAAAAA==";
        #endregion
        #endif
        #endregion

        #region Public Properties
        /// <remarks />
        public PropertyState<double> leftTempAlarm
        {
            get
            {
                return m_leftTempAlarm;
            }

            set
            {
                if (!Object.ReferenceEquals(m_leftTempAlarm, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_leftTempAlarm = value;
            }
        }

        /// <remarks />
        public PropertyState<double> rightTempAlarm
        {
            get
            {
                return m_rightTempAlarm;
            }

            set
            {
                if (!Object.ReferenceEquals(m_rightTempAlarm, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_rightTempAlarm = value;
            }
        }

        /// <remarks />
        public PropertyState<double> vacuumAlarmValue
        {
            get
            {
                return m_vacuumAlarmValue;
            }

            set
            {
                if (!Object.ReferenceEquals(m_vacuumAlarmValue, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_vacuumAlarmValue = value;
            }
        }
        #endregion

        #region Overridden Methods
        /// <remarks />
        public override void GetChildren(
            ISystemContext context,
            IList<BaseInstanceState> children)
        {
            if (m_leftTempAlarm != null)
            {
                children.Add(m_leftTempAlarm);
            }

            if (m_rightTempAlarm != null)
            {
                children.Add(m_rightTempAlarm);
            }

            if (m_vacuumAlarmValue != null)
            {
                children.Add(m_vacuumAlarmValue);
            }

            base.GetChildren(context, children);
        }
            
        /// <remarks />
        protected override BaseInstanceState FindChild(
            ISystemContext context,
            QualifiedName browseName,
            bool createOrReplace,
            BaseInstanceState replacement)
        {
            if (QualifiedName.IsNull(browseName))
            {
                return null;
            }

            BaseInstanceState instance = null;

            switch (browseName.Name)
            {
                case Oven.BrowseNames.leftTempAlarm:
                {
                    if (createOrReplace)
                    {
                        if (leftTempAlarm == null)
                        {
                            if (replacement == null)
                            {
                                leftTempAlarm = new PropertyState<double>(this);
                            }
                            else
                            {
                                leftTempAlarm = (PropertyState<double>)replacement;
                            }
                        }
                    }

                    instance = leftTempAlarm;
                    break;
                }

                case Oven.BrowseNames.rightTempAlarm:
                {
                    if (createOrReplace)
                    {
                        if (rightTempAlarm == null)
                        {
                            if (replacement == null)
                            {
                                rightTempAlarm = new PropertyState<double>(this);
                            }
                            else
                            {
                                rightTempAlarm = (PropertyState<double>)replacement;
                            }
                        }
                    }

                    instance = rightTempAlarm;
                    break;
                }

                case Oven.BrowseNames.vacuumAlarmValue:
                {
                    if (createOrReplace)
                    {
                        if (vacuumAlarmValue == null)
                        {
                            if (replacement == null)
                            {
                                vacuumAlarmValue = new PropertyState<double>(this);
                            }
                            else
                            {
                                vacuumAlarmValue = (PropertyState<double>)replacement;
                            }
                        }
                    }

                    instance = vacuumAlarmValue;
                    break;
                }
            }

            if (instance != null)
            {
                return instance;
            }

            return base.FindChild(context, browseName, createOrReplace, replacement);
        }
        #endregion

        #region Private Fields
        private PropertyState<double> m_leftTempAlarm;
        private PropertyState<double> m_rightTempAlarm;
        private PropertyState<double> m_vacuumAlarmValue;
        #endregion
    }
    #endif
    #endregion

    #region CavityAlarmState Class
    #if (!OPCUA_EXCLUDE_CavityAlarmState)
    /// <remarks />
    /// <exclude />
    [System.CodeDom.Compiler.GeneratedCodeAttribute("Opc.Ua.ModelCompiler", "1.0.0.0")]
    public partial class CavityAlarmState : BaseObjectState
    {
        #region Constructors
        /// <remarks />
        public CavityAlarmState(NodeState parent) : base(parent)
        {
        }

        /// <remarks />
        protected override NodeId GetDefaultTypeDefinitionId(NamespaceTable namespaceUris)
        {
            return Opc.Ua.NodeId.Create(Oven.ObjectTypes.CavityAlarmType, Oven.Namespaces.Oven, namespaceUris);
        }

        #if (!OPCUA_EXCLUDE_InitializationStrings)
        /// <remarks />
        protected override void Initialize(ISystemContext context)
        {
            base.Initialize(context);
            Initialize(context, InitializationString);
            InitializeOptionalChildren(context);
        }

        /// <remarks />
        protected override void Initialize(ISystemContext context, NodeState source)
        {
            InitializeOptionalChildren(context);
            base.Initialize(context, source);
        }

        /// <remarks />
        protected override void InitializeOptionalChildren(ISystemContext context)
        {
            base.InitializeOptionalChildren(context);
        }

        #region Initialization String
        private const string InitializationString =
           "AQAAABoAAABodHRwOi8vb3BjLXVhLm9yZy9VQS9PdmVuL/////8EYIACAQAAAAEAFwAAAENhdml0eUFs" +
           "YXJtVHlwZUluc3RhbmNlAQFmAAEBZgBmAAAA/////wgAAAAVYIkKAgAAAAEACQAAAGRvb3JBbGFybQEB" +
           "ZwAALgBEZwAAAAAB/////wEB/////wAAAAAVYIkKAgAAAAEAEQAAAGxlZnRNZWNoVGVtcEFsYXJtAQFo" +
           "AAAuAERoAAAAAAH/////AQH/////AAAAABVgiQoCAAAAAQAUAAAAbGVmdFBsYXRlRGV0ZWN0QWxhcm0B" +
           "AWkAAC4ARGkAAAAAAf////8BAf////8AAAAAFWCJCgIAAAABABIAAAByaWdodE1lY2hUZW1wQWxhcm0B" +
           "AWoAAC4ARGoAAAAAAf////8BAf////8AAAAAFWCJCgIAAAABABUAAAByaWdodFBsYXRlRGV0ZWN0QWxh" +
           "cm0BAWsAAC4ARGsAAAAAAf////8BAf////8AAAAAFWCJCgIAAAABAAsAAAB2YWN1dW1BbGFybQEBbAAA" +
           "LgBEbAAAAAAB/////wEB/////wAAAAAVYIkKAgAAAAEAEgAAAHZhY3V1bUJyZWFrZXJBbGFybQEBbQAA" +
           "LgBEbQAAAAAB/////wEB/////wAAAAAVYIkKAgAAAAEAEQAAAHZhY3V1bUdhdWdlMUFsYXJtAQFuAAAu" +
           "AERuAAAAAAH/////AQH/////AAAAAA==";
        #endregion
        #endif
        #endregion

        #region Public Properties
        /// <remarks />
        public PropertyState<bool> doorAlarm
        {
            get
            {
                return m_doorAlarm;
            }

            set
            {
                if (!Object.ReferenceEquals(m_doorAlarm, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_doorAlarm = value;
            }
        }

        /// <remarks />
        public PropertyState<bool> leftMechTempAlarm
        {
            get
            {
                return m_leftMechTempAlarm;
            }

            set
            {
                if (!Object.ReferenceEquals(m_leftMechTempAlarm, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_leftMechTempAlarm = value;
            }
        }

        /// <remarks />
        public PropertyState<bool> leftPlateDetectAlarm
        {
            get
            {
                return m_leftPlateDetectAlarm;
            }

            set
            {
                if (!Object.ReferenceEquals(m_leftPlateDetectAlarm, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_leftPlateDetectAlarm = value;
            }
        }

        /// <remarks />
        public PropertyState<bool> rightMechTempAlarm
        {
            get
            {
                return m_rightMechTempAlarm;
            }

            set
            {
                if (!Object.ReferenceEquals(m_rightMechTempAlarm, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_rightMechTempAlarm = value;
            }
        }

        /// <remarks />
        public PropertyState<bool> rightPlateDetectAlarm
        {
            get
            {
                return m_rightPlateDetectAlarm;
            }

            set
            {
                if (!Object.ReferenceEquals(m_rightPlateDetectAlarm, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_rightPlateDetectAlarm = value;
            }
        }

        /// <remarks />
        public PropertyState<bool> vacuumAlarm
        {
            get
            {
                return m_vacuumAlarm;
            }

            set
            {
                if (!Object.ReferenceEquals(m_vacuumAlarm, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_vacuumAlarm = value;
            }
        }

        /// <remarks />
        public PropertyState<bool> vacuumBreakerAlarm
        {
            get
            {
                return m_vacuumBreakerAlarm;
            }

            set
            {
                if (!Object.ReferenceEquals(m_vacuumBreakerAlarm, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_vacuumBreakerAlarm = value;
            }
        }

        /// <remarks />
        public PropertyState<bool> vacuumGauge1Alarm
        {
            get
            {
                return m_vacuumGauge1Alarm;
            }

            set
            {
                if (!Object.ReferenceEquals(m_vacuumGauge1Alarm, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_vacuumGauge1Alarm = value;
            }
        }
        #endregion

        #region Overridden Methods
        /// <remarks />
        public override void GetChildren(
            ISystemContext context,
            IList<BaseInstanceState> children)
        {
            if (m_doorAlarm != null)
            {
                children.Add(m_doorAlarm);
            }

            if (m_leftMechTempAlarm != null)
            {
                children.Add(m_leftMechTempAlarm);
            }

            if (m_leftPlateDetectAlarm != null)
            {
                children.Add(m_leftPlateDetectAlarm);
            }

            if (m_rightMechTempAlarm != null)
            {
                children.Add(m_rightMechTempAlarm);
            }

            if (m_rightPlateDetectAlarm != null)
            {
                children.Add(m_rightPlateDetectAlarm);
            }

            if (m_vacuumAlarm != null)
            {
                children.Add(m_vacuumAlarm);
            }

            if (m_vacuumBreakerAlarm != null)
            {
                children.Add(m_vacuumBreakerAlarm);
            }

            if (m_vacuumGauge1Alarm != null)
            {
                children.Add(m_vacuumGauge1Alarm);
            }

            base.GetChildren(context, children);
        }
            
        /// <remarks />
        protected override BaseInstanceState FindChild(
            ISystemContext context,
            QualifiedName browseName,
            bool createOrReplace,
            BaseInstanceState replacement)
        {
            if (QualifiedName.IsNull(browseName))
            {
                return null;
            }

            BaseInstanceState instance = null;

            switch (browseName.Name)
            {
                case Oven.BrowseNames.doorAlarm:
                {
                    if (createOrReplace)
                    {
                        if (doorAlarm == null)
                        {
                            if (replacement == null)
                            {
                                doorAlarm = new PropertyState<bool>(this);
                            }
                            else
                            {
                                doorAlarm = (PropertyState<bool>)replacement;
                            }
                        }
                    }

                    instance = doorAlarm;
                    break;
                }

                case Oven.BrowseNames.leftMechTempAlarm:
                {
                    if (createOrReplace)
                    {
                        if (leftMechTempAlarm == null)
                        {
                            if (replacement == null)
                            {
                                leftMechTempAlarm = new PropertyState<bool>(this);
                            }
                            else
                            {
                                leftMechTempAlarm = (PropertyState<bool>)replacement;
                            }
                        }
                    }

                    instance = leftMechTempAlarm;
                    break;
                }

                case Oven.BrowseNames.leftPlateDetectAlarm:
                {
                    if (createOrReplace)
                    {
                        if (leftPlateDetectAlarm == null)
                        {
                            if (replacement == null)
                            {
                                leftPlateDetectAlarm = new PropertyState<bool>(this);
                            }
                            else
                            {
                                leftPlateDetectAlarm = (PropertyState<bool>)replacement;
                            }
                        }
                    }

                    instance = leftPlateDetectAlarm;
                    break;
                }

                case Oven.BrowseNames.rightMechTempAlarm:
                {
                    if (createOrReplace)
                    {
                        if (rightMechTempAlarm == null)
                        {
                            if (replacement == null)
                            {
                                rightMechTempAlarm = new PropertyState<bool>(this);
                            }
                            else
                            {
                                rightMechTempAlarm = (PropertyState<bool>)replacement;
                            }
                        }
                    }

                    instance = rightMechTempAlarm;
                    break;
                }

                case Oven.BrowseNames.rightPlateDetectAlarm:
                {
                    if (createOrReplace)
                    {
                        if (rightPlateDetectAlarm == null)
                        {
                            if (replacement == null)
                            {
                                rightPlateDetectAlarm = new PropertyState<bool>(this);
                            }
                            else
                            {
                                rightPlateDetectAlarm = (PropertyState<bool>)replacement;
                            }
                        }
                    }

                    instance = rightPlateDetectAlarm;
                    break;
                }

                case Oven.BrowseNames.vacuumAlarm:
                {
                    if (createOrReplace)
                    {
                        if (vacuumAlarm == null)
                        {
                            if (replacement == null)
                            {
                                vacuumAlarm = new PropertyState<bool>(this);
                            }
                            else
                            {
                                vacuumAlarm = (PropertyState<bool>)replacement;
                            }
                        }
                    }

                    instance = vacuumAlarm;
                    break;
                }

                case Oven.BrowseNames.vacuumBreakerAlarm:
                {
                    if (createOrReplace)
                    {
                        if (vacuumBreakerAlarm == null)
                        {
                            if (replacement == null)
                            {
                                vacuumBreakerAlarm = new PropertyState<bool>(this);
                            }
                            else
                            {
                                vacuumBreakerAlarm = (PropertyState<bool>)replacement;
                            }
                        }
                    }

                    instance = vacuumBreakerAlarm;
                    break;
                }

                case Oven.BrowseNames.vacuumGauge1Alarm:
                {
                    if (createOrReplace)
                    {
                        if (vacuumGauge1Alarm == null)
                        {
                            if (replacement == null)
                            {
                                vacuumGauge1Alarm = new PropertyState<bool>(this);
                            }
                            else
                            {
                                vacuumGauge1Alarm = (PropertyState<bool>)replacement;
                            }
                        }
                    }

                    instance = vacuumGauge1Alarm;
                    break;
                }
            }

            if (instance != null)
            {
                return instance;
            }

            return base.FindChild(context, browseName, createOrReplace, replacement);
        }
        #endregion

        #region Private Fields
        private PropertyState<bool> m_doorAlarm;
        private PropertyState<bool> m_leftMechTempAlarm;
        private PropertyState<bool> m_leftPlateDetectAlarm;
        private PropertyState<bool> m_rightMechTempAlarm;
        private PropertyState<bool> m_rightPlateDetectAlarm;
        private PropertyState<bool> m_vacuumAlarm;
        private PropertyState<bool> m_vacuumBreakerAlarm;
        private PropertyState<bool> m_vacuumGauge1Alarm;
        #endregion
    }
    #endif
    #endregion

    #region CavityState Class
    #if (!OPCUA_EXCLUDE_CavityState)
    /// <remarks />
    /// <exclude />
    [System.CodeDom.Compiler.GeneratedCodeAttribute("Opc.Ua.ModelCompiler", "1.0.0.0")]
    public partial class CavityState : BaseObjectState
    {
        #region Constructors
        /// <remarks />
        public CavityState(NodeState parent) : base(parent)
        {
        }

        /// <remarks />
        protected override NodeId GetDefaultTypeDefinitionId(NamespaceTable namespaceUris)
        {
            return Opc.Ua.NodeId.Create(Oven.ObjectTypes.CavityType, Oven.Namespaces.Oven, namespaceUris);
        }

        #if (!OPCUA_EXCLUDE_InitializationStrings)
        /// <remarks />
        protected override void Initialize(ISystemContext context)
        {
            base.Initialize(context);
            Initialize(context, InitializationString);
            InitializeOptionalChildren(context);
        }

        /// <remarks />
        protected override void Initialize(ISystemContext context, NodeState source)
        {
            InitializeOptionalChildren(context);
            base.Initialize(context, source);
        }

        /// <remarks />
        protected override void InitializeOptionalChildren(ISystemContext context)
        {
            base.InitializeOptionalChildren(context);
        }

        #region Initialization String
        private const string InitializationString =
           "AQAAABoAAABodHRwOi8vb3BjLXVhLm9yZy9VQS9PdmVuL/////+EYIACAQAAAAEAEgAAAENhdml0eVR5" +
           "cGVJbnN0YW5jZQEBbwABAW8AbwAAAAH/////BQAAAARgwAoBAAAABQAAAFN0YXRlAQAFAAAAc3RhdGUB" +
           "AXAAAC8BAUQAcAAAAP////8FAAAAFWCJCgIAAAABAAkAAABkb29yU3RhdGUBAXEAAC4ARHEAAAAABf//" +
           "//8BAf////8AAAAAFWCJCgIAAAABAAoAAABkd2VsbFN0YXRlAQFyAAAuAERyAAAAAAX/////AQH/////" +
           "AAAAABVgiQoCAAAAAQAQAAAAcGxhdGVIZWF0ZXJTdGF0ZQEBcwAALgBEcwAAAAAF/////wEB/////wAA" +
           "AAAVYIkKAgAAAAEABQAAAHN0YXRlAQF0AAAuAER0AAAAAAX/////AQH/////AAAAABVgiQoCAAAAAQAS" +
           "AAAAdmFjdXVtQnJlYWtlclN0YXRlAQF1AAAuAER1AAAAAAX/////AQH/////AAAAAARgwAoBAAAABgAA" +
           "AFBhcmFtcwEABgAAAHBhcmFtcwEBdgAALwEBSgB2AAAA/////xIAAAAVYIkKAgAAAAEAEQAAAGN5Y2xl" +
           "Qmxvd1ByZXNzdXJlAQF3AAAuAER3AAAAAAf/////AQH/////AAAAABVgiQoCAAAAAQANAAAAY3ljbGVC" +
           "bG93VGltZQEBeAAALgBEeAAAAAAH/////wEB/////wAAAAAVYIkKAgAAAAEADQAAAGN5Y2xlSG9sZFRp" +
           "bWUBAXkAAC4ARHkAAAAAB/////8BAf////8AAAAAFWCJCgIAAAABAA0AAABjeWNsZUludGVydmFsAQF6" +
           "AAAuAER6AAAAAAf/////AQH/////AAAAABVgiQoCAAAAAQAKAAAAY3ljbGVUaW1lcwEBewAALgBEewAA" +
           "AAAH/////wEB/////wAAAAAVYIkKAgAAAAEABwAAAG1heFRlbXABAXwAAC4ARHwAAAAAC/////8BAf//" +
           "//8AAAAAFWCJCgIAAAABAAcAAABtaW5UZW1wAQF9AAAuAER9AAAAAAv/////AQH/////AAAAABVgiQoC" +
           "AAAAAQATAAAAcHJlaGVhdEJsb3dQcmVzc3VyZQEBfgAALgBEfgAAAAAH/////wEB/////wAAAAAVYIkK" +
           "AgAAAAEADwAAAHByZWhlYXRQdW1wVGltZQEBfwAALgBEfwAAAAAH/////wEB/////wAAAAAVYIkKAgAA" +
           "AAEACwAAAHByZWhlYXRUaW1lAQGAAAAuAESAAAAAAAf/////AQH/////AAAAABVgiQoCAAAAAQAHAAAA" +
           "c2V0VGVtcAEBgQAALgBEgQAAAAAL/////wEB/////wAAAAAVYIkKAgAAAAEABwAAAHZhY3V1bUEBAYIA" +
           "AC4ARIIAAAAAB/////8BAf////8AAAAAFWCJCgIAAAABAAcAAAB2YWN1dW1CAQGDAAAuAESDAAAAAAf/" +
           "////AQH/////AAAAABVgiQoCAAAAAQAVAAAAdmFjdXVtQnJlYWtlclByZXNzdXJlAQGEAAAuAESEAAAA" +
           "AAf/////AQH/////AAAAABVgiQoCAAAAAQARAAAAdmFjdXVtQnJlYWtlclRpbWUBAYUAAC4ARIUAAAAA" +
           "B/////8BAf////8AAAAAFWCJCgIAAAABAA4AAAB2YWN1dW1Ib2xkVGltZQEBhgAALgBEhgAAAAAH////" +
           "/wEB/////wAAAAAVYIkKAgAAAAEADwAAAHZhY3V1bVB1bXBUaW1lQQEBhwAALgBEhwAAAAAH/////wEB" +
           "/////wAAAAAVYIkKAgAAAAEADwAAAHZhY3V1bVB1bXBUaW1lQgEBiAAALgBEiAAAAAAH/////wEB////" +
           "/wAAAAAEYMAKAQAAAAQAAABEYXRhAQAEAAAAZGF0YQEBiQAALwEBXQCJAAAA/////wQAAAAVYIkKAgAA" +
           "AAEACwAAAGN1cnJlbnRUZW1wAQGKAAAuAESKAAAAAAv/////AQH/////AAAAABVgiQoCAAAAAQAKAAAA" +
           "cGF0cm9sVGVtcAEBiwAALgBEiwAAAAAL/////wEB/////wAAAAAVYIkKAgAAAAEACwAAAHJ1bm5pbmdU" +
           "aW1lAQGMAAAuAESMAAAAAAf/////AQH/////AAAAABVgiQoCAAAAAQAGAAAAdmFjdXVtAQGNAAAuAESN" +
           "AAAAAAf/////AQH/////AAAAAARgwAoBAAAACQAAAEFsYXJtRGF0YQEACQAAAGFsYXJtRGF0YQEBjgAA" +
           "LwEBYgCOAAAA/////wMAAAAVYIkKAgAAAAEADQAAAGxlZnRUZW1wQWxhcm0BAY8AAC4ARI8AAAAAC///" +
           "//8BAf////8AAAAAFWCJCgIAAAABAA4AAAByaWdodFRlbXBBbGFybQEBkAAALgBEkAAAAAAL/////wEB" +
           "/////wAAAAAVYIkKAgAAAAEAEAAAAHZhY3V1bUFsYXJtVmFsdWUBAZEAAC4ARJEAAAAAC/////8BAf//" +
           "//8AAAAABGDACgEAAAAFAAAAQWxhcm0BAAUAAABhbGFybQEBkgAALwEBZgCSAAAA/////wgAAAAVYIkK" +
           "AgAAAAEACQAAAGRvb3JBbGFybQEBkwAALgBEkwAAAAAB/////wEB/////wAAAAAVYIkKAgAAAAEAEQAA" +
           "AGxlZnRNZWNoVGVtcEFsYXJtAQGUAAAuAESUAAAAAAH/////AQH/////AAAAABVgiQoCAAAAAQAUAAAA" +
           "bGVmdFBsYXRlRGV0ZWN0QWxhcm0BAZUAAC4ARJUAAAAAAf////8BAf////8AAAAAFWCJCgIAAAABABIA" +
           "AAByaWdodE1lY2hUZW1wQWxhcm0BAZYAAC4ARJYAAAAAAf////8BAf////8AAAAAFWCJCgIAAAABABUA" +
           "AAByaWdodFBsYXRlRGV0ZWN0QWxhcm0BAZcAAC4ARJcAAAAAAf////8BAf////8AAAAAFWCJCgIAAAAB" +
           "AAsAAAB2YWN1dW1BbGFybQEBmAAALgBEmAAAAAAB/////wEB/////wAAAAAVYIkKAgAAAAEAEgAAAHZh" +
           "Y3V1bUJyZWFrZXJBbGFybQEBmQAALgBEmQAAAAAB/////wEB/////wAAAAAVYIkKAgAAAAEAEQAAAHZh" +
           "Y3V1bUdhdWdlMUFsYXJtAQGaAAAuAESaAAAAAAH/////AQH/////AAAAAA==";
        #endregion
        #endif
        #endregion

        #region Public Properties
        /// <remarks />
        public CavityStateState State
        {
            get
            {
                return m_state;
            }

            set
            {
                if (!Object.ReferenceEquals(m_state, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_state = value;
            }
        }

        /// <remarks />
        public CavityParamState Params
        {
            get
            {
                return m_params;
            }

            set
            {
                if (!Object.ReferenceEquals(m_params, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_params = value;
            }
        }

        /// <remarks />
        public CavityDataState Data
        {
            get
            {
                return m_data;
            }

            set
            {
                if (!Object.ReferenceEquals(m_data, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_data = value;
            }
        }

        /// <remarks />
        public CavityAlarmDataState AlarmData
        {
            get
            {
                return m_alarmData;
            }

            set
            {
                if (!Object.ReferenceEquals(m_alarmData, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_alarmData = value;
            }
        }

        /// <remarks />
        public CavityAlarmState Alarm
        {
            get
            {
                return m_alarm;
            }

            set
            {
                if (!Object.ReferenceEquals(m_alarm, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_alarm = value;
            }
        }
        #endregion

        #region Overridden Methods
        /// <remarks />
        public override void GetChildren(
            ISystemContext context,
            IList<BaseInstanceState> children)
        {
            if (m_state != null)
            {
                children.Add(m_state);
            }

            if (m_params != null)
            {
                children.Add(m_params);
            }

            if (m_data != null)
            {
                children.Add(m_data);
            }

            if (m_alarmData != null)
            {
                children.Add(m_alarmData);
            }

            if (m_alarm != null)
            {
                children.Add(m_alarm);
            }

            base.GetChildren(context, children);
        }
            
        /// <remarks />
        protected override BaseInstanceState FindChild(
            ISystemContext context,
            QualifiedName browseName,
            bool createOrReplace,
            BaseInstanceState replacement)
        {
            if (QualifiedName.IsNull(browseName))
            {
                return null;
            }

            BaseInstanceState instance = null;

            switch (browseName.Name)
            {
                case Oven.BrowseNames.State:
                {
                    if (createOrReplace)
                    {
                        if (State == null)
                        {
                            if (replacement == null)
                            {
                                State = new CavityStateState(this);
                            }
                            else
                            {
                                State = (CavityStateState)replacement;
                            }
                        }
                    }

                    instance = State;
                    break;
                }

                case Oven.BrowseNames.Params:
                {
                    if (createOrReplace)
                    {
                        if (Params == null)
                        {
                            if (replacement == null)
                            {
                                Params = new CavityParamState(this);
                            }
                            else
                            {
                                Params = (CavityParamState)replacement;
                            }
                        }
                    }

                    instance = Params;
                    break;
                }

                case Oven.BrowseNames.Data:
                {
                    if (createOrReplace)
                    {
                        if (Data == null)
                        {
                            if (replacement == null)
                            {
                                Data = new CavityDataState(this);
                            }
                            else
                            {
                                Data = (CavityDataState)replacement;
                            }
                        }
                    }

                    instance = Data;
                    break;
                }

                case Oven.BrowseNames.AlarmData:
                {
                    if (createOrReplace)
                    {
                        if (AlarmData == null)
                        {
                            if (replacement == null)
                            {
                                AlarmData = new CavityAlarmDataState(this);
                            }
                            else
                            {
                                AlarmData = (CavityAlarmDataState)replacement;
                            }
                        }
                    }

                    instance = AlarmData;
                    break;
                }

                case Oven.BrowseNames.Alarm:
                {
                    if (createOrReplace)
                    {
                        if (Alarm == null)
                        {
                            if (replacement == null)
                            {
                                Alarm = new CavityAlarmState(this);
                            }
                            else
                            {
                                Alarm = (CavityAlarmState)replacement;
                            }
                        }
                    }

                    instance = Alarm;
                    break;
                }
            }

            if (instance != null)
            {
                return instance;
            }

            return base.FindChild(context, browseName, createOrReplace, replacement);
        }
        #endregion

        #region Private Fields
        private CavityStateState m_state;
        private CavityParamState m_params;
        private CavityDataState m_data;
        private CavityAlarmDataState m_alarmData;
        private CavityAlarmState m_alarm;
        #endregion
    }
    #endif
    #endregion

    #region OnloadStateState Class
    #if (!OPCUA_EXCLUDE_OnloadStateState)
    /// <remarks />
    /// <exclude />
    [System.CodeDom.Compiler.GeneratedCodeAttribute("Opc.Ua.ModelCompiler", "1.0.0.0")]
    public partial class OnloadStateState : BaseObjectState
    {
        #region Constructors
        /// <remarks />
        public OnloadStateState(NodeState parent) : base(parent)
        {
        }

        /// <remarks />
        protected override NodeId GetDefaultTypeDefinitionId(NamespaceTable namespaceUris)
        {
            return Opc.Ua.NodeId.Create(Oven.ObjectTypes.OnloadStateType, Oven.Namespaces.Oven, namespaceUris);
        }

        #if (!OPCUA_EXCLUDE_InitializationStrings)
        /// <remarks />
        protected override void Initialize(ISystemContext context)
        {
            base.Initialize(context);
            Initialize(context, InitializationString);
            InitializeOptionalChildren(context);
        }

        /// <remarks />
        protected override void Initialize(ISystemContext context, NodeState source)
        {
            InitializeOptionalChildren(context);
            base.Initialize(context, source);
        }

        /// <remarks />
        protected override void InitializeOptionalChildren(ISystemContext context)
        {
            base.InitializeOptionalChildren(context);
        }

        #region Initialization String
        private const string InitializationString =
           "AQAAABoAAABodHRwOi8vb3BjLXVhLm9yZy9VQS9PdmVuL/////8EYIACAQAAAAEAFwAAAE9ubG9hZFN0" +
           "YXRlVHlwZUluc3RhbmNlAQGbAAEBmwCbAAAA/////w0AAAAVYIkKAgAAAAEABQAAAHN0YXRlAQGcAAAu" +
           "AEScAAAAAAX/////AQH/////AAAAABVgiQoCAAAAAQAPAAAAcGxhdDFQbGF0ZVN0YXRlAQGdAAAuAESd" +
           "AAAAAAX/////AQH/////AAAAABVgiQoCAAAAAQAPAAAAcGxhdDJQbGF0ZVN0YXRlAQGeAAAuAESeAAAA" +
           "AAX/////AQH/////AAAAABVgiQoCAAAAAQAPAAAAcGxhdDNQbGF0ZVN0YXRlAQGfAAAuAESfAAAAAAX/" +
           "////AQH/////AAAAABVgiQoCAAAAAQAQAAAAcGxhdDFQbGF0ZUJhdE51bQEBoAAALgBEoAAAAAAF////" +
           "/wEB/////wAAAAAVYIkKAgAAAAEAEAAAAHBsYXQyUGxhdGVCYXROdW0BAaEAAC4ARKEAAAAABf////8B" +
           "Af////8AAAAAFWCJCgIAAAABABAAAABwbGF0M1BsYXRlQmF0TnVtAQGiAAAuAESiAAAAAAX/////AQH/" +
           "////AAAAABVgiQoCAAAAAQAOAAAAcm9ib3RTYWZlU3RhdGUBAaMAAC4ARKMAAAAAAf////8BAf////8A" +
           "AAAAFWCJCgIAAAABAA0AAABidWZQbGF0MVN0YXRlAQGkAAAuAESkAAAAAAH/////AQH/////AAAAABVg" +
           "iQoCAAAAAQANAAAAYnVmUGxhdDJTdGF0ZQEBpQAALgBEpQAAAAAB/////wEB/////wAAAAAVYIkKAgAA" +
           "AAEADQAAAGJ1ZlBsYXQzU3RhdGUBAaYAAC4ARKYAAAAAAf////8BAf////8AAAAAFWCJCgIAAAABAA0A" +
           "AABidWZQbGF0NFN0YXRlAQGnAAAuAESnAAAAAAH/////AQH/////AAAAABVgiQoCAAAAAQANAAAAYnVm" +
           "UGxhdDVTdGF0ZQEBqAAALgBEqAAAAAAB/////wEB/////wAAAAA=";
        #endregion
        #endif
        #endregion

        #region Public Properties
        /// <remarks />
        public PropertyState<ushort> state
        {
            get
            {
                return m_state;
            }

            set
            {
                if (!Object.ReferenceEquals(m_state, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_state = value;
            }
        }

        /// <remarks />
        public PropertyState<ushort> plat1PlateState
        {
            get
            {
                return m_plat1PlateState;
            }

            set
            {
                if (!Object.ReferenceEquals(m_plat1PlateState, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_plat1PlateState = value;
            }
        }

        /// <remarks />
        public PropertyState<ushort> plat2PlateState
        {
            get
            {
                return m_plat2PlateState;
            }

            set
            {
                if (!Object.ReferenceEquals(m_plat2PlateState, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_plat2PlateState = value;
            }
        }

        /// <remarks />
        public PropertyState<ushort> plat3PlateState
        {
            get
            {
                return m_plat3PlateState;
            }

            set
            {
                if (!Object.ReferenceEquals(m_plat3PlateState, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_plat3PlateState = value;
            }
        }

        /// <remarks />
        public PropertyState<ushort> plat1PlateBatNum
        {
            get
            {
                return m_plat1PlateBatNum;
            }

            set
            {
                if (!Object.ReferenceEquals(m_plat1PlateBatNum, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_plat1PlateBatNum = value;
            }
        }

        /// <remarks />
        public PropertyState<ushort> plat2PlateBatNum
        {
            get
            {
                return m_plat2PlateBatNum;
            }

            set
            {
                if (!Object.ReferenceEquals(m_plat2PlateBatNum, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_plat2PlateBatNum = value;
            }
        }

        /// <remarks />
        public PropertyState<ushort> plat3PlateBatNum
        {
            get
            {
                return m_plat3PlateBatNum;
            }

            set
            {
                if (!Object.ReferenceEquals(m_plat3PlateBatNum, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_plat3PlateBatNum = value;
            }
        }

        /// <remarks />
        public PropertyState<bool> robotSafeState
        {
            get
            {
                return m_robotSafeState;
            }

            set
            {
                if (!Object.ReferenceEquals(m_robotSafeState, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_robotSafeState = value;
            }
        }

        /// <remarks />
        public PropertyState<bool> bufPlat1State
        {
            get
            {
                return m_bufPlat1State;
            }

            set
            {
                if (!Object.ReferenceEquals(m_bufPlat1State, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_bufPlat1State = value;
            }
        }

        /// <remarks />
        public PropertyState<bool> bufPlat2State
        {
            get
            {
                return m_bufPlat2State;
            }

            set
            {
                if (!Object.ReferenceEquals(m_bufPlat2State, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_bufPlat2State = value;
            }
        }

        /// <remarks />
        public PropertyState<bool> bufPlat3State
        {
            get
            {
                return m_bufPlat3State;
            }

            set
            {
                if (!Object.ReferenceEquals(m_bufPlat3State, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_bufPlat3State = value;
            }
        }

        /// <remarks />
        public PropertyState<bool> bufPlat4State
        {
            get
            {
                return m_bufPlat4State;
            }

            set
            {
                if (!Object.ReferenceEquals(m_bufPlat4State, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_bufPlat4State = value;
            }
        }

        /// <remarks />
        public PropertyState<bool> bufPlat5State
        {
            get
            {
                return m_bufPlat5State;
            }

            set
            {
                if (!Object.ReferenceEquals(m_bufPlat5State, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_bufPlat5State = value;
            }
        }
        #endregion

        #region Overridden Methods
        /// <remarks />
        public override void GetChildren(
            ISystemContext context,
            IList<BaseInstanceState> children)
        {
            if (m_state != null)
            {
                children.Add(m_state);
            }

            if (m_plat1PlateState != null)
            {
                children.Add(m_plat1PlateState);
            }

            if (m_plat2PlateState != null)
            {
                children.Add(m_plat2PlateState);
            }

            if (m_plat3PlateState != null)
            {
                children.Add(m_plat3PlateState);
            }

            if (m_plat1PlateBatNum != null)
            {
                children.Add(m_plat1PlateBatNum);
            }

            if (m_plat2PlateBatNum != null)
            {
                children.Add(m_plat2PlateBatNum);
            }

            if (m_plat3PlateBatNum != null)
            {
                children.Add(m_plat3PlateBatNum);
            }

            if (m_robotSafeState != null)
            {
                children.Add(m_robotSafeState);
            }

            if (m_bufPlat1State != null)
            {
                children.Add(m_bufPlat1State);
            }

            if (m_bufPlat2State != null)
            {
                children.Add(m_bufPlat2State);
            }

            if (m_bufPlat3State != null)
            {
                children.Add(m_bufPlat3State);
            }

            if (m_bufPlat4State != null)
            {
                children.Add(m_bufPlat4State);
            }

            if (m_bufPlat5State != null)
            {
                children.Add(m_bufPlat5State);
            }

            base.GetChildren(context, children);
        }
            
        /// <remarks />
        protected override BaseInstanceState FindChild(
            ISystemContext context,
            QualifiedName browseName,
            bool createOrReplace,
            BaseInstanceState replacement)
        {
            if (QualifiedName.IsNull(browseName))
            {
                return null;
            }

            BaseInstanceState instance = null;

            switch (browseName.Name)
            {
                case Oven.BrowseNames.state:
                {
                    if (createOrReplace)
                    {
                        if (state == null)
                        {
                            if (replacement == null)
                            {
                                state = new PropertyState<ushort>(this);
                            }
                            else
                            {
                                state = (PropertyState<ushort>)replacement;
                            }
                        }
                    }

                    instance = state;
                    break;
                }

                case Oven.BrowseNames.plat1PlateState:
                {
                    if (createOrReplace)
                    {
                        if (plat1PlateState == null)
                        {
                            if (replacement == null)
                            {
                                plat1PlateState = new PropertyState<ushort>(this);
                            }
                            else
                            {
                                plat1PlateState = (PropertyState<ushort>)replacement;
                            }
                        }
                    }

                    instance = plat1PlateState;
                    break;
                }

                case Oven.BrowseNames.plat2PlateState:
                {
                    if (createOrReplace)
                    {
                        if (plat2PlateState == null)
                        {
                            if (replacement == null)
                            {
                                plat2PlateState = new PropertyState<ushort>(this);
                            }
                            else
                            {
                                plat2PlateState = (PropertyState<ushort>)replacement;
                            }
                        }
                    }

                    instance = plat2PlateState;
                    break;
                }

                case Oven.BrowseNames.plat3PlateState:
                {
                    if (createOrReplace)
                    {
                        if (plat3PlateState == null)
                        {
                            if (replacement == null)
                            {
                                plat3PlateState = new PropertyState<ushort>(this);
                            }
                            else
                            {
                                plat3PlateState = (PropertyState<ushort>)replacement;
                            }
                        }
                    }

                    instance = plat3PlateState;
                    break;
                }

                case Oven.BrowseNames.plat1PlateBatNum:
                {
                    if (createOrReplace)
                    {
                        if (plat1PlateBatNum == null)
                        {
                            if (replacement == null)
                            {
                                plat1PlateBatNum = new PropertyState<ushort>(this);
                            }
                            else
                            {
                                plat1PlateBatNum = (PropertyState<ushort>)replacement;
                            }
                        }
                    }

                    instance = plat1PlateBatNum;
                    break;
                }

                case Oven.BrowseNames.plat2PlateBatNum:
                {
                    if (createOrReplace)
                    {
                        if (plat2PlateBatNum == null)
                        {
                            if (replacement == null)
                            {
                                plat2PlateBatNum = new PropertyState<ushort>(this);
                            }
                            else
                            {
                                plat2PlateBatNum = (PropertyState<ushort>)replacement;
                            }
                        }
                    }

                    instance = plat2PlateBatNum;
                    break;
                }

                case Oven.BrowseNames.plat3PlateBatNum:
                {
                    if (createOrReplace)
                    {
                        if (plat3PlateBatNum == null)
                        {
                            if (replacement == null)
                            {
                                plat3PlateBatNum = new PropertyState<ushort>(this);
                            }
                            else
                            {
                                plat3PlateBatNum = (PropertyState<ushort>)replacement;
                            }
                        }
                    }

                    instance = plat3PlateBatNum;
                    break;
                }

                case Oven.BrowseNames.robotSafeState:
                {
                    if (createOrReplace)
                    {
                        if (robotSafeState == null)
                        {
                            if (replacement == null)
                            {
                                robotSafeState = new PropertyState<bool>(this);
                            }
                            else
                            {
                                robotSafeState = (PropertyState<bool>)replacement;
                            }
                        }
                    }

                    instance = robotSafeState;
                    break;
                }

                case Oven.BrowseNames.bufPlat1State:
                {
                    if (createOrReplace)
                    {
                        if (bufPlat1State == null)
                        {
                            if (replacement == null)
                            {
                                bufPlat1State = new PropertyState<bool>(this);
                            }
                            else
                            {
                                bufPlat1State = (PropertyState<bool>)replacement;
                            }
                        }
                    }

                    instance = bufPlat1State;
                    break;
                }

                case Oven.BrowseNames.bufPlat2State:
                {
                    if (createOrReplace)
                    {
                        if (bufPlat2State == null)
                        {
                            if (replacement == null)
                            {
                                bufPlat2State = new PropertyState<bool>(this);
                            }
                            else
                            {
                                bufPlat2State = (PropertyState<bool>)replacement;
                            }
                        }
                    }

                    instance = bufPlat2State;
                    break;
                }

                case Oven.BrowseNames.bufPlat3State:
                {
                    if (createOrReplace)
                    {
                        if (bufPlat3State == null)
                        {
                            if (replacement == null)
                            {
                                bufPlat3State = new PropertyState<bool>(this);
                            }
                            else
                            {
                                bufPlat3State = (PropertyState<bool>)replacement;
                            }
                        }
                    }

                    instance = bufPlat3State;
                    break;
                }

                case Oven.BrowseNames.bufPlat4State:
                {
                    if (createOrReplace)
                    {
                        if (bufPlat4State == null)
                        {
                            if (replacement == null)
                            {
                                bufPlat4State = new PropertyState<bool>(this);
                            }
                            else
                            {
                                bufPlat4State = (PropertyState<bool>)replacement;
                            }
                        }
                    }

                    instance = bufPlat4State;
                    break;
                }

                case Oven.BrowseNames.bufPlat5State:
                {
                    if (createOrReplace)
                    {
                        if (bufPlat5State == null)
                        {
                            if (replacement == null)
                            {
                                bufPlat5State = new PropertyState<bool>(this);
                            }
                            else
                            {
                                bufPlat5State = (PropertyState<bool>)replacement;
                            }
                        }
                    }

                    instance = bufPlat5State;
                    break;
                }
            }

            if (instance != null)
            {
                return instance;
            }

            return base.FindChild(context, browseName, createOrReplace, replacement);
        }
        #endregion

        #region Private Fields
        private PropertyState<ushort> m_state;
        private PropertyState<ushort> m_plat1PlateState;
        private PropertyState<ushort> m_plat2PlateState;
        private PropertyState<ushort> m_plat3PlateState;
        private PropertyState<ushort> m_plat1PlateBatNum;
        private PropertyState<ushort> m_plat2PlateBatNum;
        private PropertyState<ushort> m_plat3PlateBatNum;
        private PropertyState<bool> m_robotSafeState;
        private PropertyState<bool> m_bufPlat1State;
        private PropertyState<bool> m_bufPlat2State;
        private PropertyState<bool> m_bufPlat3State;
        private PropertyState<bool> m_bufPlat4State;
        private PropertyState<bool> m_bufPlat5State;
        #endregion
    }
    #endif
    #endregion

    #region OnloadAlarmState Class
    #if (!OPCUA_EXCLUDE_OnloadAlarmState)
    /// <remarks />
    /// <exclude />
    [System.CodeDom.Compiler.GeneratedCodeAttribute("Opc.Ua.ModelCompiler", "1.0.0.0")]
    public partial class OnloadAlarmState : BaseObjectState
    {
        #region Constructors
        /// <remarks />
        public OnloadAlarmState(NodeState parent) : base(parent)
        {
        }

        /// <remarks />
        protected override NodeId GetDefaultTypeDefinitionId(NamespaceTable namespaceUris)
        {
            return Opc.Ua.NodeId.Create(Oven.ObjectTypes.OnloadAlarmType, Oven.Namespaces.Oven, namespaceUris);
        }

        #if (!OPCUA_EXCLUDE_InitializationStrings)
        /// <remarks />
        protected override void Initialize(ISystemContext context)
        {
            base.Initialize(context);
            Initialize(context, InitializationString);
            InitializeOptionalChildren(context);
        }

        /// <remarks />
        protected override void Initialize(ISystemContext context, NodeState source)
        {
            InitializeOptionalChildren(context);
            base.Initialize(context, source);
        }

        /// <remarks />
        protected override void InitializeOptionalChildren(ISystemContext context)
        {
            base.InitializeOptionalChildren(context);
        }

        #region Initialization String
        private const string InitializationString =
           "AQAAABoAAABodHRwOi8vb3BjLXVhLm9yZy9VQS9PdmVuL/////8EYIACAQAAAAEAFwAAAE9ubG9hZEFs" +
           "YXJtVHlwZUluc3RhbmNlAQGpAAEBqQCpAAAA/////wQAAAAVYIkKAgAAAAEADQAAAHNjYW5uZXIxQWxh" +
           "cm0BAaoAAC4ARKoAAAAAAf////8BAf////8AAAAAFWCJCgIAAAABAA0AAABzY2FubmVyMkFsYXJtAQGr" +
           "AAAuAESrAAAAAAH/////AQH/////AAAAABVgiQoCAAAAAQARAAAAcGxhdGVTY2FubmVyQWxhcm0BAawA" +
           "AC4ARKwAAAAAAf////8BAf////8AAAAAFWCJCgIAAAABAAoAAAByb2JvdEFsYXJtAQGtAAAuAEStAAAA" +
           "AAH/////AQH/////AAAAAA==";
        #endregion
        #endif
        #endregion

        #region Public Properties
        /// <remarks />
        public PropertyState<bool> scanner1Alarm
        {
            get
            {
                return m_scanner1Alarm;
            }

            set
            {
                if (!Object.ReferenceEquals(m_scanner1Alarm, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_scanner1Alarm = value;
            }
        }

        /// <remarks />
        public PropertyState<bool> scanner2Alarm
        {
            get
            {
                return m_scanner2Alarm;
            }

            set
            {
                if (!Object.ReferenceEquals(m_scanner2Alarm, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_scanner2Alarm = value;
            }
        }

        /// <remarks />
        public PropertyState<bool> plateScannerAlarm
        {
            get
            {
                return m_plateScannerAlarm;
            }

            set
            {
                if (!Object.ReferenceEquals(m_plateScannerAlarm, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_plateScannerAlarm = value;
            }
        }

        /// <remarks />
        public PropertyState<bool> robotAlarm
        {
            get
            {
                return m_robotAlarm;
            }

            set
            {
                if (!Object.ReferenceEquals(m_robotAlarm, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_robotAlarm = value;
            }
        }
        #endregion

        #region Overridden Methods
        /// <remarks />
        public override void GetChildren(
            ISystemContext context,
            IList<BaseInstanceState> children)
        {
            if (m_scanner1Alarm != null)
            {
                children.Add(m_scanner1Alarm);
            }

            if (m_scanner2Alarm != null)
            {
                children.Add(m_scanner2Alarm);
            }

            if (m_plateScannerAlarm != null)
            {
                children.Add(m_plateScannerAlarm);
            }

            if (m_robotAlarm != null)
            {
                children.Add(m_robotAlarm);
            }

            base.GetChildren(context, children);
        }
            
        /// <remarks />
        protected override BaseInstanceState FindChild(
            ISystemContext context,
            QualifiedName browseName,
            bool createOrReplace,
            BaseInstanceState replacement)
        {
            if (QualifiedName.IsNull(browseName))
            {
                return null;
            }

            BaseInstanceState instance = null;

            switch (browseName.Name)
            {
                case Oven.BrowseNames.scanner1Alarm:
                {
                    if (createOrReplace)
                    {
                        if (scanner1Alarm == null)
                        {
                            if (replacement == null)
                            {
                                scanner1Alarm = new PropertyState<bool>(this);
                            }
                            else
                            {
                                scanner1Alarm = (PropertyState<bool>)replacement;
                            }
                        }
                    }

                    instance = scanner1Alarm;
                    break;
                }

                case Oven.BrowseNames.scanner2Alarm:
                {
                    if (createOrReplace)
                    {
                        if (scanner2Alarm == null)
                        {
                            if (replacement == null)
                            {
                                scanner2Alarm = new PropertyState<bool>(this);
                            }
                            else
                            {
                                scanner2Alarm = (PropertyState<bool>)replacement;
                            }
                        }
                    }

                    instance = scanner2Alarm;
                    break;
                }

                case Oven.BrowseNames.plateScannerAlarm:
                {
                    if (createOrReplace)
                    {
                        if (plateScannerAlarm == null)
                        {
                            if (replacement == null)
                            {
                                plateScannerAlarm = new PropertyState<bool>(this);
                            }
                            else
                            {
                                plateScannerAlarm = (PropertyState<bool>)replacement;
                            }
                        }
                    }

                    instance = plateScannerAlarm;
                    break;
                }

                case Oven.BrowseNames.robotAlarm:
                {
                    if (createOrReplace)
                    {
                        if (robotAlarm == null)
                        {
                            if (replacement == null)
                            {
                                robotAlarm = new PropertyState<bool>(this);
                            }
                            else
                            {
                                robotAlarm = (PropertyState<bool>)replacement;
                            }
                        }
                    }

                    instance = robotAlarm;
                    break;
                }
            }

            if (instance != null)
            {
                return instance;
            }

            return base.FindChild(context, browseName, createOrReplace, replacement);
        }
        #endregion

        #region Private Fields
        private PropertyState<bool> m_scanner1Alarm;
        private PropertyState<bool> m_scanner2Alarm;
        private PropertyState<bool> m_plateScannerAlarm;
        private PropertyState<bool> m_robotAlarm;
        #endregion
    }
    #endif
    #endregion

    #region OnloadState Class
    #if (!OPCUA_EXCLUDE_OnloadState)
    /// <remarks />
    /// <exclude />
    [System.CodeDom.Compiler.GeneratedCodeAttribute("Opc.Ua.ModelCompiler", "1.0.0.0")]
    public partial class OnloadState : BaseObjectState
    {
        #region Constructors
        /// <remarks />
        public OnloadState(NodeState parent) : base(parent)
        {
        }

        /// <remarks />
        protected override NodeId GetDefaultTypeDefinitionId(NamespaceTable namespaceUris)
        {
            return Opc.Ua.NodeId.Create(Oven.ObjectTypes.OnloadType, Oven.Namespaces.Oven, namespaceUris);
        }

        #if (!OPCUA_EXCLUDE_InitializationStrings)
        /// <remarks />
        protected override void Initialize(ISystemContext context)
        {
            base.Initialize(context);
            Initialize(context, InitializationString);
            InitializeOptionalChildren(context);
        }

        /// <remarks />
        protected override void Initialize(ISystemContext context, NodeState source)
        {
            InitializeOptionalChildren(context);
            base.Initialize(context, source);
        }

        /// <remarks />
        protected override void InitializeOptionalChildren(ISystemContext context)
        {
            base.InitializeOptionalChildren(context);
        }

        #region Initialization String
        private const string InitializationString =
           "AQAAABoAAABodHRwOi8vb3BjLXVhLm9yZy9VQS9PdmVuL/////+EYIACAQAAAAEAEgAAAE9ubG9hZFR5" +
           "cGVJbnN0YW5jZQEBrgABAa4ArgAAAAH/////AwAAAARgwAoBAAAABQAAAFN0YXRlAQAFAAAAc3RhdGUB" +
           "Aa8AAC8BAZsArwAAAP////8NAAAAFWCJCgIAAAABAAUAAABzdGF0ZQEBsAAALgBEsAAAAAAF/////wEB" +
           "/////wAAAAAVYIkKAgAAAAEADwAAAHBsYXQxUGxhdGVTdGF0ZQEBsQAALgBEsQAAAAAF/////wEB////" +
           "/wAAAAAVYIkKAgAAAAEADwAAAHBsYXQyUGxhdGVTdGF0ZQEBsgAALgBEsgAAAAAF/////wEB/////wAA" +
           "AAAVYIkKAgAAAAEADwAAAHBsYXQzUGxhdGVTdGF0ZQEBswAALgBEswAAAAAF/////wEB/////wAAAAAV" +
           "YIkKAgAAAAEAEAAAAHBsYXQxUGxhdGVCYXROdW0BAbQAAC4ARLQAAAAABf////8BAf////8AAAAAFWCJ" +
           "CgIAAAABABAAAABwbGF0MlBsYXRlQmF0TnVtAQG1AAAuAES1AAAAAAX/////AQH/////AAAAABVgiQoC" +
           "AAAAAQAQAAAAcGxhdDNQbGF0ZUJhdE51bQEBtgAALgBEtgAAAAAF/////wEB/////wAAAAAVYIkKAgAA" +
           "AAEADgAAAHJvYm90U2FmZVN0YXRlAQG3AAAuAES3AAAAAAH/////AQH/////AAAAABVgiQoCAAAAAQAN" +
           "AAAAYnVmUGxhdDFTdGF0ZQEBuAAALgBEuAAAAAAB/////wEB/////wAAAAAVYIkKAgAAAAEADQAAAGJ1" +
           "ZlBsYXQyU3RhdGUBAbkAAC4ARLkAAAAAAf////8BAf////8AAAAAFWCJCgIAAAABAA0AAABidWZQbGF0" +
           "M1N0YXRlAQG6AAAuAES6AAAAAAH/////AQH/////AAAAABVgiQoCAAAAAQANAAAAYnVmUGxhdDRTdGF0" +
           "ZQEBuwAALgBEuwAAAAAB/////wEB/////wAAAAAVYIkKAgAAAAEADQAAAGJ1ZlBsYXQ1U3RhdGUBAbwA" +
           "AC4ARLwAAAAAAf////8BAf////8AAAAABGDACgEAAAAFAAAAQWxhcm0BAAUAAABhbGFybQEBvQAALwEB" +
           "qQC9AAAA/////wQAAAAVYIkKAgAAAAEADQAAAHNjYW5uZXIxQWxhcm0BAb4AAC4ARL4AAAAAAf////8B" +
           "Af////8AAAAAFWCJCgIAAAABAA0AAABzY2FubmVyMkFsYXJtAQG/AAAuAES/AAAAAAH/////AQH/////" +
           "AAAAABVgiQoCAAAAAQARAAAAcGxhdGVTY2FubmVyQWxhcm0BAcAAAC4ARMAAAAAAAf////8BAf////8A" +
           "AAAAFWCJCgIAAAABAAoAAAByb2JvdEFsYXJtAQHBAAAuAETBAAAAAAH/////AQH/////AAAAAIRggAoB" +
           "AAAAAQAKAAAAU2ltdWxhdGlvbgEBwgAALwEBAQDCAAAAAf////8LAAAAFWCJCgIAAAAAAAwAAABDdXJy" +
           "ZW50U3RhdGUBAcMAAC8BAMgKwwAAAAAV/////wEB/////wIAAAAVYIkKAgAAAAAAAgAAAElkAQHEAAAu" +
           "AETEAAAAABH/////AQH/////AAAAABVgiQoCAAAAAAAGAAAATnVtYmVyAQHGAAAuAETGAAAAAAf/////" +
           "AQH/////AAAAABVgiQoCAAAAAAAOAAAATGFzdFRyYW5zaXRpb24BAcgAAC8BAM8KyAAAAAAV/////wEB" +
           "/////wMAAAAVYIkKAgAAAAAAAgAAAElkAQHJAAAuAETJAAAAABH/////AQH/////AAAAABVgiQoCAAAA" +
           "AAAGAAAATnVtYmVyAQHLAAAuAETLAAAAAAf/////AQH/////AAAAABVgiQoCAAAAAAAOAAAAVHJhbnNp" +
           "dGlvblRpbWUBAcwAAC4ARMwAAAABACYB/////wEB/////wAAAAAVYIkKAgAAAAAACQAAAERlbGV0YWJs" +
           "ZQEB0AAALgBE0AAAAAAB/////wEB/////wAAAAAVYIkKAgAAAAAACgAAAEF1dG9EZWxldGUBAdEAAC4A" +
           "RNEAAAAAAf////8BAf////8AAAAAFWCJCgIAAAAAAAwAAABSZWN5Y2xlQ291bnQBAdIAAC4ARNIAAAAA" +
           "Bv////8BAf////8AAAAANWCJCgIAAAABAAoAAABVcGRhdGVSYXRlAQHhAAMAAAAAJgAAAFRoZSByYXRl" +
           "IGF0IHdoaWNoIHRoZSBzaW11bGF0aW9uIHJ1bnMuAC4AROEAAAAAB/////8DA/////8AAAAAJGGCCgQA" +
           "AAABAAUAAABTdGFydAEB4gADAAAAAEsAAABDYXVzZXMgdGhlIFByb2dyYW0gdG8gdHJhbnNpdGlvbiBm" +
           "cm9tIHRoZSBSZWFkeSBzdGF0ZSB0byB0aGUgUnVubmluZyBzdGF0ZS4ALwEBPgDiAAAAAQH/////AAAA" +
           "ACRhggoEAAAAAQAHAAAAU3VzcGVuZAEB4wADAAAAAE8AAABDYXVzZXMgdGhlIFByb2dyYW0gdG8gdHJh" +
           "bnNpdGlvbiBmcm9tIHRoZSBSdW5uaW5nIHN0YXRlIHRvIHRoZSBTdXNwZW5kZWQgc3RhdGUuAC8BAT8A" +
           "4wAAAAEB/////wAAAAAkYYIKBAAAAAEABgAAAFJlc3VtZQEB5AADAAAAAE8AAABDYXVzZXMgdGhlIFBy" +
           "b2dyYW0gdG8gdHJhbnNpdGlvbiBmcm9tIHRoZSBTdXNwZW5kZWQgc3RhdGUgdG8gdGhlIFJ1bm5pbmcg" +
           "c3RhdGUuAC8BAUAA5AAAAAEB/////wAAAAAkYYIKBAAAAAEABAAAAEhhbHQBAeUAAwAAAABgAAAAQ2F1" +
           "c2VzIHRoZSBQcm9ncmFtIHRvIHRyYW5zaXRpb24gZnJvbSB0aGUgUmVhZHksIFJ1bm5pbmcgb3IgU3Vz" +
           "cGVuZGVkIHN0YXRlIHRvIHRoZSBIYWx0ZWQgc3RhdGUuAC8BAUEA5QAAAAEB/////wAAAAAkYYIKBAAA" +
           "AAEABQAAAFJlc2V0AQHmAAMAAAAASgAAAENhdXNlcyB0aGUgUHJvZ3JhbSB0byB0cmFuc2l0aW9uIGZy" +
           "b20gdGhlIEhhbHRlZCBzdGF0ZSB0byB0aGUgUmVhZHkgc3RhdGUuAC8BAUIA5gAAAAEB/////wAAAAA=";
        #endregion
        #endif
        #endregion

        #region Public Properties
        /// <remarks />
        public OnloadStateState State
        {
            get
            {
                return m_state;
            }

            set
            {
                if (!Object.ReferenceEquals(m_state, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_state = value;
            }
        }

        /// <remarks />
        public OnloadAlarmState Alarm
        {
            get
            {
                return m_alarm;
            }

            set
            {
                if (!Object.ReferenceEquals(m_alarm, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_alarm = value;
            }
        }

        /// <remarks />
        public BakingStateMachineState Simulation
        {
            get
            {
                return m_simulation;
            }

            set
            {
                if (!Object.ReferenceEquals(m_simulation, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_simulation = value;
            }
        }
        #endregion

        #region Overridden Methods
        /// <remarks />
        public override void GetChildren(
            ISystemContext context,
            IList<BaseInstanceState> children)
        {
            if (m_state != null)
            {
                children.Add(m_state);
            }

            if (m_alarm != null)
            {
                children.Add(m_alarm);
            }

            if (m_simulation != null)
            {
                children.Add(m_simulation);
            }

            base.GetChildren(context, children);
        }
            
        /// <remarks />
        protected override BaseInstanceState FindChild(
            ISystemContext context,
            QualifiedName browseName,
            bool createOrReplace,
            BaseInstanceState replacement)
        {
            if (QualifiedName.IsNull(browseName))
            {
                return null;
            }

            BaseInstanceState instance = null;

            switch (browseName.Name)
            {
                case Oven.BrowseNames.State:
                {
                    if (createOrReplace)
                    {
                        if (State == null)
                        {
                            if (replacement == null)
                            {
                                State = new OnloadStateState(this);
                            }
                            else
                            {
                                State = (OnloadStateState)replacement;
                            }
                        }
                    }

                    instance = State;
                    break;
                }

                case Oven.BrowseNames.Alarm:
                {
                    if (createOrReplace)
                    {
                        if (Alarm == null)
                        {
                            if (replacement == null)
                            {
                                Alarm = new OnloadAlarmState(this);
                            }
                            else
                            {
                                Alarm = (OnloadAlarmState)replacement;
                            }
                        }
                    }

                    instance = Alarm;
                    break;
                }

                case Oven.BrowseNames.Simulation:
                {
                    if (createOrReplace)
                    {
                        if (Simulation == null)
                        {
                            if (replacement == null)
                            {
                                Simulation = new BakingStateMachineState(this);
                            }
                            else
                            {
                                Simulation = (BakingStateMachineState)replacement;
                            }
                        }
                    }

                    instance = Simulation;
                    break;
                }
            }

            if (instance != null)
            {
                return instance;
            }

            return base.FindChild(context, browseName, createOrReplace, replacement);
        }
        #endregion

        #region Private Fields
        private OnloadStateState m_state;
        private OnloadAlarmState m_alarm;
        private BakingStateMachineState m_simulation;
        #endregion
    }
    #endif
    #endregion

    #region OffloadStateState Class
    #if (!OPCUA_EXCLUDE_OffloadStateState)
    /// <remarks />
    /// <exclude />
    [System.CodeDom.Compiler.GeneratedCodeAttribute("Opc.Ua.ModelCompiler", "1.0.0.0")]
    public partial class OffloadStateState : BaseObjectState
    {
        #region Constructors
        /// <remarks />
        public OffloadStateState(NodeState parent) : base(parent)
        {
        }

        /// <remarks />
        protected override NodeId GetDefaultTypeDefinitionId(NamespaceTable namespaceUris)
        {
            return Opc.Ua.NodeId.Create(Oven.ObjectTypes.OffloadStateType, Oven.Namespaces.Oven, namespaceUris);
        }

        #if (!OPCUA_EXCLUDE_InitializationStrings)
        /// <remarks />
        protected override void Initialize(ISystemContext context)
        {
            base.Initialize(context);
            Initialize(context, InitializationString);
            InitializeOptionalChildren(context);
        }

        /// <remarks />
        protected override void Initialize(ISystemContext context, NodeState source)
        {
            InitializeOptionalChildren(context);
            base.Initialize(context, source);
        }

        /// <remarks />
        protected override void InitializeOptionalChildren(ISystemContext context)
        {
            base.InitializeOptionalChildren(context);
        }

        #region Initialization String
        private const string InitializationString =
           "AQAAABoAAABodHRwOi8vb3BjLXVhLm9yZy9VQS9PdmVuL/////8EYIACAQAAAAEAGAAAAE9mZmxvYWRT" +
           "dGF0ZVR5cGVJbnN0YW5jZQEB5wABAecA5wAAAP////8GAAAAFWCJCgIAAAABAAUAAABzdGF0ZQEB6AAA" +
           "LgBE6AAAAAAF/////wEB/////wAAAAAVYIkKAgAAAAEADwAAAHBsYXQxUGxhdGVTdGF0ZQEB6QAALgBE" +
           "6QAAAAAF/////wEB/////wAAAAAVYIkKAgAAAAEADwAAAHBsYXQyUGxhdGVTdGF0ZQEB6gAALgBE6gAA" +
           "AAAF/////wEB/////wAAAAAVYIkKAgAAAAEAEAAAAHBsYXQxUGxhdGVCYXROdW0BAesAAC4AROsAAAAA" +
           "Bf////8BAf////8AAAAAFWCJCgIAAAABABAAAABwbGF0MlBsYXRlQmF0TnVtAQHsAAAuAETsAAAAAAX/" +
           "////AQH/////AAAAABVgiQoCAAAAAQAOAAAAcm9ib3RTYWZlU3RhdGUBAe0AAC4ARO0AAAAAAf////8B" +
           "Af////8AAAAA";
        #endregion
        #endif
        #endregion

        #region Public Properties
        /// <remarks />
        public PropertyState<ushort> state
        {
            get
            {
                return m_state;
            }

            set
            {
                if (!Object.ReferenceEquals(m_state, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_state = value;
            }
        }

        /// <remarks />
        public PropertyState<ushort> plat1PlateState
        {
            get
            {
                return m_plat1PlateState;
            }

            set
            {
                if (!Object.ReferenceEquals(m_plat1PlateState, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_plat1PlateState = value;
            }
        }

        /// <remarks />
        public PropertyState<ushort> plat2PlateState
        {
            get
            {
                return m_plat2PlateState;
            }

            set
            {
                if (!Object.ReferenceEquals(m_plat2PlateState, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_plat2PlateState = value;
            }
        }

        /// <remarks />
        public PropertyState<ushort> plat1PlateBatNum
        {
            get
            {
                return m_plat1PlateBatNum;
            }

            set
            {
                if (!Object.ReferenceEquals(m_plat1PlateBatNum, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_plat1PlateBatNum = value;
            }
        }

        /// <remarks />
        public PropertyState<ushort> plat2PlateBatNum
        {
            get
            {
                return m_plat2PlateBatNum;
            }

            set
            {
                if (!Object.ReferenceEquals(m_plat2PlateBatNum, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_plat2PlateBatNum = value;
            }
        }

        /// <remarks />
        public PropertyState<bool> robotSafeState
        {
            get
            {
                return m_robotSafeState;
            }

            set
            {
                if (!Object.ReferenceEquals(m_robotSafeState, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_robotSafeState = value;
            }
        }
        #endregion

        #region Overridden Methods
        /// <remarks />
        public override void GetChildren(
            ISystemContext context,
            IList<BaseInstanceState> children)
        {
            if (m_state != null)
            {
                children.Add(m_state);
            }

            if (m_plat1PlateState != null)
            {
                children.Add(m_plat1PlateState);
            }

            if (m_plat2PlateState != null)
            {
                children.Add(m_plat2PlateState);
            }

            if (m_plat1PlateBatNum != null)
            {
                children.Add(m_plat1PlateBatNum);
            }

            if (m_plat2PlateBatNum != null)
            {
                children.Add(m_plat2PlateBatNum);
            }

            if (m_robotSafeState != null)
            {
                children.Add(m_robotSafeState);
            }

            base.GetChildren(context, children);
        }
            
        /// <remarks />
        protected override BaseInstanceState FindChild(
            ISystemContext context,
            QualifiedName browseName,
            bool createOrReplace,
            BaseInstanceState replacement)
        {
            if (QualifiedName.IsNull(browseName))
            {
                return null;
            }

            BaseInstanceState instance = null;

            switch (browseName.Name)
            {
                case Oven.BrowseNames.state:
                {
                    if (createOrReplace)
                    {
                        if (state == null)
                        {
                            if (replacement == null)
                            {
                                state = new PropertyState<ushort>(this);
                            }
                            else
                            {
                                state = (PropertyState<ushort>)replacement;
                            }
                        }
                    }

                    instance = state;
                    break;
                }

                case Oven.BrowseNames.plat1PlateState:
                {
                    if (createOrReplace)
                    {
                        if (plat1PlateState == null)
                        {
                            if (replacement == null)
                            {
                                plat1PlateState = new PropertyState<ushort>(this);
                            }
                            else
                            {
                                plat1PlateState = (PropertyState<ushort>)replacement;
                            }
                        }
                    }

                    instance = plat1PlateState;
                    break;
                }

                case Oven.BrowseNames.plat2PlateState:
                {
                    if (createOrReplace)
                    {
                        if (plat2PlateState == null)
                        {
                            if (replacement == null)
                            {
                                plat2PlateState = new PropertyState<ushort>(this);
                            }
                            else
                            {
                                plat2PlateState = (PropertyState<ushort>)replacement;
                            }
                        }
                    }

                    instance = plat2PlateState;
                    break;
                }

                case Oven.BrowseNames.plat1PlateBatNum:
                {
                    if (createOrReplace)
                    {
                        if (plat1PlateBatNum == null)
                        {
                            if (replacement == null)
                            {
                                plat1PlateBatNum = new PropertyState<ushort>(this);
                            }
                            else
                            {
                                plat1PlateBatNum = (PropertyState<ushort>)replacement;
                            }
                        }
                    }

                    instance = plat1PlateBatNum;
                    break;
                }

                case Oven.BrowseNames.plat2PlateBatNum:
                {
                    if (createOrReplace)
                    {
                        if (plat2PlateBatNum == null)
                        {
                            if (replacement == null)
                            {
                                plat2PlateBatNum = new PropertyState<ushort>(this);
                            }
                            else
                            {
                                plat2PlateBatNum = (PropertyState<ushort>)replacement;
                            }
                        }
                    }

                    instance = plat2PlateBatNum;
                    break;
                }

                case Oven.BrowseNames.robotSafeState:
                {
                    if (createOrReplace)
                    {
                        if (robotSafeState == null)
                        {
                            if (replacement == null)
                            {
                                robotSafeState = new PropertyState<bool>(this);
                            }
                            else
                            {
                                robotSafeState = (PropertyState<bool>)replacement;
                            }
                        }
                    }

                    instance = robotSafeState;
                    break;
                }
            }

            if (instance != null)
            {
                return instance;
            }

            return base.FindChild(context, browseName, createOrReplace, replacement);
        }
        #endregion

        #region Private Fields
        private PropertyState<ushort> m_state;
        private PropertyState<ushort> m_plat1PlateState;
        private PropertyState<ushort> m_plat2PlateState;
        private PropertyState<ushort> m_plat1PlateBatNum;
        private PropertyState<ushort> m_plat2PlateBatNum;
        private PropertyState<bool> m_robotSafeState;
        #endregion
    }
    #endif
    #endregion

    #region OffloadAlarmState Class
    #if (!OPCUA_EXCLUDE_OffloadAlarmState)
    /// <remarks />
    /// <exclude />
    [System.CodeDom.Compiler.GeneratedCodeAttribute("Opc.Ua.ModelCompiler", "1.0.0.0")]
    public partial class OffloadAlarmState : BaseObjectState
    {
        #region Constructors
        /// <remarks />
        public OffloadAlarmState(NodeState parent) : base(parent)
        {
        }

        /// <remarks />
        protected override NodeId GetDefaultTypeDefinitionId(NamespaceTable namespaceUris)
        {
            return Opc.Ua.NodeId.Create(Oven.ObjectTypes.OffloadAlarmType, Oven.Namespaces.Oven, namespaceUris);
        }

        #if (!OPCUA_EXCLUDE_InitializationStrings)
        /// <remarks />
        protected override void Initialize(ISystemContext context)
        {
            base.Initialize(context);
            Initialize(context, InitializationString);
            InitializeOptionalChildren(context);
        }

        /// <remarks />
        protected override void Initialize(ISystemContext context, NodeState source)
        {
            InitializeOptionalChildren(context);
            base.Initialize(context, source);
        }

        /// <remarks />
        protected override void InitializeOptionalChildren(ISystemContext context)
        {
            base.InitializeOptionalChildren(context);
        }

        #region Initialization String
        private const string InitializationString =
           "AQAAABoAAABodHRwOi8vb3BjLXVhLm9yZy9VQS9PdmVuL/////8EYIACAQAAAAEAGAAAAE9mZmxvYWRB" +
           "bGFybVR5cGVJbnN0YW5jZQEB7gABAe4A7gAAAP////8EAAAAFWCJCgIAAAABAAsAAABmaW5nZXJBbGFy" +
           "bQEB7wAALgBE7wAAAAAB/////wEB/////wAAAAAVYIkKAgAAAAEADwAAAGZpbmdlckNvbW1BbGFybQEB" +
           "8AAALgBE8AAAAAAB/////wEB/////wAAAAAVYIkKAgAAAAEACgAAAHBsYXQxQWxhcm0BAfEAAC4ARPEA" +
           "AAAAAf////8BAf////8AAAAAFWCJCgIAAAABAAoAAABwbGF0MkFsYXJtAQHyAAAuAETyAAAAAAH/////" +
           "AQH/////AAAAAA==";
        #endregion
        #endif
        #endregion

        #region Public Properties
        /// <remarks />
        public PropertyState<bool> fingerAlarm
        {
            get
            {
                return m_fingerAlarm;
            }

            set
            {
                if (!Object.ReferenceEquals(m_fingerAlarm, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_fingerAlarm = value;
            }
        }

        /// <remarks />
        public PropertyState<bool> fingerCommAlarm
        {
            get
            {
                return m_fingerCommAlarm;
            }

            set
            {
                if (!Object.ReferenceEquals(m_fingerCommAlarm, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_fingerCommAlarm = value;
            }
        }

        /// <remarks />
        public PropertyState<bool> plat1Alarm
        {
            get
            {
                return m_plat1Alarm;
            }

            set
            {
                if (!Object.ReferenceEquals(m_plat1Alarm, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_plat1Alarm = value;
            }
        }

        /// <remarks />
        public PropertyState<bool> plat2Alarm
        {
            get
            {
                return m_plat2Alarm;
            }

            set
            {
                if (!Object.ReferenceEquals(m_plat2Alarm, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_plat2Alarm = value;
            }
        }
        #endregion

        #region Overridden Methods
        /// <remarks />
        public override void GetChildren(
            ISystemContext context,
            IList<BaseInstanceState> children)
        {
            if (m_fingerAlarm != null)
            {
                children.Add(m_fingerAlarm);
            }

            if (m_fingerCommAlarm != null)
            {
                children.Add(m_fingerCommAlarm);
            }

            if (m_plat1Alarm != null)
            {
                children.Add(m_plat1Alarm);
            }

            if (m_plat2Alarm != null)
            {
                children.Add(m_plat2Alarm);
            }

            base.GetChildren(context, children);
        }
            
        /// <remarks />
        protected override BaseInstanceState FindChild(
            ISystemContext context,
            QualifiedName browseName,
            bool createOrReplace,
            BaseInstanceState replacement)
        {
            if (QualifiedName.IsNull(browseName))
            {
                return null;
            }

            BaseInstanceState instance = null;

            switch (browseName.Name)
            {
                case Oven.BrowseNames.fingerAlarm:
                {
                    if (createOrReplace)
                    {
                        if (fingerAlarm == null)
                        {
                            if (replacement == null)
                            {
                                fingerAlarm = new PropertyState<bool>(this);
                            }
                            else
                            {
                                fingerAlarm = (PropertyState<bool>)replacement;
                            }
                        }
                    }

                    instance = fingerAlarm;
                    break;
                }

                case Oven.BrowseNames.fingerCommAlarm:
                {
                    if (createOrReplace)
                    {
                        if (fingerCommAlarm == null)
                        {
                            if (replacement == null)
                            {
                                fingerCommAlarm = new PropertyState<bool>(this);
                            }
                            else
                            {
                                fingerCommAlarm = (PropertyState<bool>)replacement;
                            }
                        }
                    }

                    instance = fingerCommAlarm;
                    break;
                }

                case Oven.BrowseNames.plat1Alarm:
                {
                    if (createOrReplace)
                    {
                        if (plat1Alarm == null)
                        {
                            if (replacement == null)
                            {
                                plat1Alarm = new PropertyState<bool>(this);
                            }
                            else
                            {
                                plat1Alarm = (PropertyState<bool>)replacement;
                            }
                        }
                    }

                    instance = plat1Alarm;
                    break;
                }

                case Oven.BrowseNames.plat2Alarm:
                {
                    if (createOrReplace)
                    {
                        if (plat2Alarm == null)
                        {
                            if (replacement == null)
                            {
                                plat2Alarm = new PropertyState<bool>(this);
                            }
                            else
                            {
                                plat2Alarm = (PropertyState<bool>)replacement;
                            }
                        }
                    }

                    instance = plat2Alarm;
                    break;
                }
            }

            if (instance != null)
            {
                return instance;
            }

            return base.FindChild(context, browseName, createOrReplace, replacement);
        }
        #endregion

        #region Private Fields
        private PropertyState<bool> m_fingerAlarm;
        private PropertyState<bool> m_fingerCommAlarm;
        private PropertyState<bool> m_plat1Alarm;
        private PropertyState<bool> m_plat2Alarm;
        #endregion
    }
    #endif
    #endregion

    #region OffloadState Class
    #if (!OPCUA_EXCLUDE_OffloadState)
    /// <remarks />
    /// <exclude />
    [System.CodeDom.Compiler.GeneratedCodeAttribute("Opc.Ua.ModelCompiler", "1.0.0.0")]
    public partial class OffloadState : BaseObjectState
    {
        #region Constructors
        /// <remarks />
        public OffloadState(NodeState parent) : base(parent)
        {
        }

        /// <remarks />
        protected override NodeId GetDefaultTypeDefinitionId(NamespaceTable namespaceUris)
        {
            return Opc.Ua.NodeId.Create(Oven.ObjectTypes.OffloadType, Oven.Namespaces.Oven, namespaceUris);
        }

        #if (!OPCUA_EXCLUDE_InitializationStrings)
        /// <remarks />
        protected override void Initialize(ISystemContext context)
        {
            base.Initialize(context);
            Initialize(context, InitializationString);
            InitializeOptionalChildren(context);
        }

        /// <remarks />
        protected override void Initialize(ISystemContext context, NodeState source)
        {
            InitializeOptionalChildren(context);
            base.Initialize(context, source);
        }

        /// <remarks />
        protected override void InitializeOptionalChildren(ISystemContext context)
        {
            base.InitializeOptionalChildren(context);
        }

        #region Initialization String
        private const string InitializationString =
           "AQAAABoAAABodHRwOi8vb3BjLXVhLm9yZy9VQS9PdmVuL/////+EYIACAQAAAAEAEwAAAE9mZmxvYWRU" +
           "eXBlSW5zdGFuY2UBAfMAAQHzAPMAAAAB/////wMAAAAEYMAKAQAAAAUAAABTdGF0ZQEABQAAAHN0YXRl" +
           "AQH0AAAvAQHnAPQAAAD/////BgAAABVgiQoCAAAAAQAFAAAAc3RhdGUBAfUAAC4ARPUAAAAABf////8B" +
           "Af////8AAAAAFWCJCgIAAAABAA8AAABwbGF0MVBsYXRlU3RhdGUBAfYAAC4ARPYAAAAABf////8BAf//" +
           "//8AAAAAFWCJCgIAAAABAA8AAABwbGF0MlBsYXRlU3RhdGUBAfcAAC4ARPcAAAAABf////8BAf////8A" +
           "AAAAFWCJCgIAAAABABAAAABwbGF0MVBsYXRlQmF0TnVtAQH4AAAuAET4AAAAAAX/////AQH/////AAAA" +
           "ABVgiQoCAAAAAQAQAAAAcGxhdDJQbGF0ZUJhdE51bQEB+QAALgBE+QAAAAAF/////wEB/////wAAAAAV" +
           "YIkKAgAAAAEADgAAAHJvYm90U2FmZVN0YXRlAQH6AAAuAET6AAAAAAH/////AQH/////AAAAAARgwAoB" +
           "AAAABQAAAEFsYXJtAQAFAAAAYWxhcm0BAfsAAC8BAe4A+wAAAP////8EAAAAFWCJCgIAAAABAAsAAABm" +
           "aW5nZXJBbGFybQEB/AAALgBE/AAAAAAB/////wEB/////wAAAAAVYIkKAgAAAAEADwAAAGZpbmdlckNv" +
           "bW1BbGFybQEB/QAALgBE/QAAAAAB/////wEB/////wAAAAAVYIkKAgAAAAEACgAAAHBsYXQxQWxhcm0B" +
           "Af4AAC4ARP4AAAAAAf////8BAf////8AAAAAFWCJCgIAAAABAAoAAABwbGF0MkFsYXJtAQH/AAAuAET/" +
           "AAAAAAH/////AQH/////AAAAAIRggAoBAAAAAQAKAAAAU2ltdWxhdGlvbgEBAAEALwEBAQAAAQAAAf//" +
           "//8LAAAAFWCJCgIAAAAAAAwAAABDdXJyZW50U3RhdGUBAQEBAC8BAMgKAQEAAAAV/////wEB/////wIA" +
           "AAAVYIkKAgAAAAAAAgAAAElkAQECAQAuAEQCAQAAABH/////AQH/////AAAAABVgiQoCAAAAAAAGAAAA" +
           "TnVtYmVyAQEEAQAuAEQEAQAAAAf/////AQH/////AAAAABVgiQoCAAAAAAAOAAAATGFzdFRyYW5zaXRp" +
           "b24BAQYBAC8BAM8KBgEAAAAV/////wEB/////wMAAAAVYIkKAgAAAAAAAgAAAElkAQEHAQAuAEQHAQAA" +
           "ABH/////AQH/////AAAAABVgiQoCAAAAAAAGAAAATnVtYmVyAQEJAQAuAEQJAQAAAAf/////AQH/////" +
           "AAAAABVgiQoCAAAAAAAOAAAAVHJhbnNpdGlvblRpbWUBAQoBAC4ARAoBAAABACYB/////wEB/////wAA" +
           "AAAVYIkKAgAAAAAACQAAAERlbGV0YWJsZQEBDgEALgBEDgEAAAAB/////wEB/////wAAAAAVYIkKAgAA" +
           "AAAACgAAAEF1dG9EZWxldGUBAQ8BAC4ARA8BAAAAAf////8BAf////8AAAAAFWCJCgIAAAAAAAwAAABS" +
           "ZWN5Y2xlQ291bnQBARABAC4ARBABAAAABv////8BAf////8AAAAANWCJCgIAAAABAAoAAABVcGRhdGVS" +
           "YXRlAQEfAQMAAAAAJgAAAFRoZSByYXRlIGF0IHdoaWNoIHRoZSBzaW11bGF0aW9uIHJ1bnMuAC4ARB8B" +
           "AAAAB/////8DA/////8AAAAAJGGCCgQAAAABAAUAAABTdGFydAEBIAEDAAAAAEsAAABDYXVzZXMgdGhl" +
           "IFByb2dyYW0gdG8gdHJhbnNpdGlvbiBmcm9tIHRoZSBSZWFkeSBzdGF0ZSB0byB0aGUgUnVubmluZyBz" +
           "dGF0ZS4ALwEBPgAgAQAAAQH/////AAAAACRhggoEAAAAAQAHAAAAU3VzcGVuZAEBIQEDAAAAAE8AAABD" +
           "YXVzZXMgdGhlIFByb2dyYW0gdG8gdHJhbnNpdGlvbiBmcm9tIHRoZSBSdW5uaW5nIHN0YXRlIHRvIHRo" +
           "ZSBTdXNwZW5kZWQgc3RhdGUuAC8BAT8AIQEAAAEB/////wAAAAAkYYIKBAAAAAEABgAAAFJlc3VtZQEB" +
           "IgEDAAAAAE8AAABDYXVzZXMgdGhlIFByb2dyYW0gdG8gdHJhbnNpdGlvbiBmcm9tIHRoZSBTdXNwZW5k" +
           "ZWQgc3RhdGUgdG8gdGhlIFJ1bm5pbmcgc3RhdGUuAC8BAUAAIgEAAAEB/////wAAAAAkYYIKBAAAAAEA" +
           "BAAAAEhhbHQBASMBAwAAAABgAAAAQ2F1c2VzIHRoZSBQcm9ncmFtIHRvIHRyYW5zaXRpb24gZnJvbSB0" +
           "aGUgUmVhZHksIFJ1bm5pbmcgb3IgU3VzcGVuZGVkIHN0YXRlIHRvIHRoZSBIYWx0ZWQgc3RhdGUuAC8B" +
           "AUEAIwEAAAEB/////wAAAAAkYYIKBAAAAAEABQAAAFJlc2V0AQEkAQMAAAAASgAAAENhdXNlcyB0aGUg" +
           "UHJvZ3JhbSB0byB0cmFuc2l0aW9uIGZyb20gdGhlIEhhbHRlZCBzdGF0ZSB0byB0aGUgUmVhZHkgc3Rh" +
           "dGUuAC8BAUIAJAEAAAEB/////wAAAAA=";
        #endregion
        #endif
        #endregion

        #region Public Properties
        /// <remarks />
        public OffloadStateState State
        {
            get
            {
                return m_state;
            }

            set
            {
                if (!Object.ReferenceEquals(m_state, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_state = value;
            }
        }

        /// <remarks />
        public OffloadAlarmState Alarm
        {
            get
            {
                return m_alarm;
            }

            set
            {
                if (!Object.ReferenceEquals(m_alarm, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_alarm = value;
            }
        }

        /// <remarks />
        public BakingStateMachineState Simulation
        {
            get
            {
                return m_simulation;
            }

            set
            {
                if (!Object.ReferenceEquals(m_simulation, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_simulation = value;
            }
        }
        #endregion

        #region Overridden Methods
        /// <remarks />
        public override void GetChildren(
            ISystemContext context,
            IList<BaseInstanceState> children)
        {
            if (m_state != null)
            {
                children.Add(m_state);
            }

            if (m_alarm != null)
            {
                children.Add(m_alarm);
            }

            if (m_simulation != null)
            {
                children.Add(m_simulation);
            }

            base.GetChildren(context, children);
        }
            
        /// <remarks />
        protected override BaseInstanceState FindChild(
            ISystemContext context,
            QualifiedName browseName,
            bool createOrReplace,
            BaseInstanceState replacement)
        {
            if (QualifiedName.IsNull(browseName))
            {
                return null;
            }

            BaseInstanceState instance = null;

            switch (browseName.Name)
            {
                case Oven.BrowseNames.State:
                {
                    if (createOrReplace)
                    {
                        if (State == null)
                        {
                            if (replacement == null)
                            {
                                State = new OffloadStateState(this);
                            }
                            else
                            {
                                State = (OffloadStateState)replacement;
                            }
                        }
                    }

                    instance = State;
                    break;
                }

                case Oven.BrowseNames.Alarm:
                {
                    if (createOrReplace)
                    {
                        if (Alarm == null)
                        {
                            if (replacement == null)
                            {
                                Alarm = new OffloadAlarmState(this);
                            }
                            else
                            {
                                Alarm = (OffloadAlarmState)replacement;
                            }
                        }
                    }

                    instance = Alarm;
                    break;
                }

                case Oven.BrowseNames.Simulation:
                {
                    if (createOrReplace)
                    {
                        if (Simulation == null)
                        {
                            if (replacement == null)
                            {
                                Simulation = new BakingStateMachineState(this);
                            }
                            else
                            {
                                Simulation = (BakingStateMachineState)replacement;
                            }
                        }
                    }

                    instance = Simulation;
                    break;
                }
            }

            if (instance != null)
            {
                return instance;
            }

            return base.FindChild(context, browseName, createOrReplace, replacement);
        }
        #endregion

        #region Private Fields
        private OffloadStateState m_state;
        private OffloadAlarmState m_alarm;
        private BakingStateMachineState m_simulation;
        #endregion
    }
    #endif
    #endregion

    #region TransferStateState Class
    #if (!OPCUA_EXCLUDE_TransferStateState)
    /// <remarks />
    /// <exclude />
    [System.CodeDom.Compiler.GeneratedCodeAttribute("Opc.Ua.ModelCompiler", "1.0.0.0")]
    public partial class TransferStateState : BaseObjectState
    {
        #region Constructors
        /// <remarks />
        public TransferStateState(NodeState parent) : base(parent)
        {
        }

        /// <remarks />
        protected override NodeId GetDefaultTypeDefinitionId(NamespaceTable namespaceUris)
        {
            return Opc.Ua.NodeId.Create(Oven.ObjectTypes.TransferStateType, Oven.Namespaces.Oven, namespaceUris);
        }

        #if (!OPCUA_EXCLUDE_InitializationStrings)
        /// <remarks />
        protected override void Initialize(ISystemContext context)
        {
            base.Initialize(context);
            Initialize(context, InitializationString);
            InitializeOptionalChildren(context);
        }

        /// <remarks />
        protected override void Initialize(ISystemContext context, NodeState source)
        {
            InitializeOptionalChildren(context);
            base.Initialize(context, source);
        }

        /// <remarks />
        protected override void InitializeOptionalChildren(ISystemContext context)
        {
            base.InitializeOptionalChildren(context);
        }

        #region Initialization String
        private const string InitializationString =
           "AQAAABoAAABodHRwOi8vb3BjLXVhLm9yZy9VQS9PdmVuL/////8EYIACAQAAAAEAGQAAAFRyYW5zZmVy" +
           "U3RhdGVUeXBlSW5zdGFuY2UBASUBAQElASUBAAD/////AgAAABVgiQoCAAAAAQAFAAAAc3RhdGUBASYB" +
           "AC4ARCYBAAAABf////8BAf////8AAAAAFWCJCgIAAAABAA4AAAByb2JvdFNhZmVTdGF0ZQEBJwEALgBE" +
           "JwEAAAAB/////wEB/////wAAAAA=";
        #endregion
        #endif
        #endregion

        #region Public Properties
        /// <remarks />
        public PropertyState<ushort> state
        {
            get
            {
                return m_state;
            }

            set
            {
                if (!Object.ReferenceEquals(m_state, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_state = value;
            }
        }

        /// <remarks />
        public PropertyState<bool> robotSafeState
        {
            get
            {
                return m_robotSafeState;
            }

            set
            {
                if (!Object.ReferenceEquals(m_robotSafeState, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_robotSafeState = value;
            }
        }
        #endregion

        #region Overridden Methods
        /// <remarks />
        public override void GetChildren(
            ISystemContext context,
            IList<BaseInstanceState> children)
        {
            if (m_state != null)
            {
                children.Add(m_state);
            }

            if (m_robotSafeState != null)
            {
                children.Add(m_robotSafeState);
            }

            base.GetChildren(context, children);
        }
            
        /// <remarks />
        protected override BaseInstanceState FindChild(
            ISystemContext context,
            QualifiedName browseName,
            bool createOrReplace,
            BaseInstanceState replacement)
        {
            if (QualifiedName.IsNull(browseName))
            {
                return null;
            }

            BaseInstanceState instance = null;

            switch (browseName.Name)
            {
                case Oven.BrowseNames.state:
                {
                    if (createOrReplace)
                    {
                        if (state == null)
                        {
                            if (replacement == null)
                            {
                                state = new PropertyState<ushort>(this);
                            }
                            else
                            {
                                state = (PropertyState<ushort>)replacement;
                            }
                        }
                    }

                    instance = state;
                    break;
                }

                case Oven.BrowseNames.robotSafeState:
                {
                    if (createOrReplace)
                    {
                        if (robotSafeState == null)
                        {
                            if (replacement == null)
                            {
                                robotSafeState = new PropertyState<bool>(this);
                            }
                            else
                            {
                                robotSafeState = (PropertyState<bool>)replacement;
                            }
                        }
                    }

                    instance = robotSafeState;
                    break;
                }
            }

            if (instance != null)
            {
                return instance;
            }

            return base.FindChild(context, browseName, createOrReplace, replacement);
        }
        #endregion

        #region Private Fields
        private PropertyState<ushort> m_state;
        private PropertyState<bool> m_robotSafeState;
        #endregion
    }
    #endif
    #endregion

    #region TransferAlarmState Class
    #if (!OPCUA_EXCLUDE_TransferAlarmState)
    /// <remarks />
    /// <exclude />
    [System.CodeDom.Compiler.GeneratedCodeAttribute("Opc.Ua.ModelCompiler", "1.0.0.0")]
    public partial class TransferAlarmState : BaseObjectState
    {
        #region Constructors
        /// <remarks />
        public TransferAlarmState(NodeState parent) : base(parent)
        {
        }

        /// <remarks />
        protected override NodeId GetDefaultTypeDefinitionId(NamespaceTable namespaceUris)
        {
            return Opc.Ua.NodeId.Create(Oven.ObjectTypes.TransferAlarmType, Oven.Namespaces.Oven, namespaceUris);
        }

        #if (!OPCUA_EXCLUDE_InitializationStrings)
        /// <remarks />
        protected override void Initialize(ISystemContext context)
        {
            base.Initialize(context);
            Initialize(context, InitializationString);
            InitializeOptionalChildren(context);
        }

        /// <remarks />
        protected override void Initialize(ISystemContext context, NodeState source)
        {
            InitializeOptionalChildren(context);
            base.Initialize(context, source);
        }

        /// <remarks />
        protected override void InitializeOptionalChildren(ISystemContext context)
        {
            base.InitializeOptionalChildren(context);
        }

        #region Initialization String
        private const string InitializationString =
           "AQAAABoAAABodHRwOi8vb3BjLXVhLm9yZy9VQS9PdmVuL/////8EYIACAQAAAAEAGQAAAFRyYW5zZmVy" +
           "QWxhcm1UeXBlSW5zdGFuY2UBASgBAQEoASgBAAD/////AgAAABVgiQoCAAAAAQAOAAAAcm9ib3RDb21t" +
           "QWxhcm0BASkBAC4ARCkBAAAAAf////8BAf////8AAAAAFWCJCgIAAAABAAoAAAByb2JvdEFsYXJtAQEq" +
           "AQAuAEQqAQAAAAH/////AQH/////AAAAAA==";
        #endregion
        #endif
        #endregion

        #region Public Properties
        /// <remarks />
        public PropertyState<bool> robotCommAlarm
        {
            get
            {
                return m_robotCommAlarm;
            }

            set
            {
                if (!Object.ReferenceEquals(m_robotCommAlarm, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_robotCommAlarm = value;
            }
        }

        /// <remarks />
        public PropertyState<bool> robotAlarm
        {
            get
            {
                return m_robotAlarm;
            }

            set
            {
                if (!Object.ReferenceEquals(m_robotAlarm, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_robotAlarm = value;
            }
        }
        #endregion

        #region Overridden Methods
        /// <remarks />
        public override void GetChildren(
            ISystemContext context,
            IList<BaseInstanceState> children)
        {
            if (m_robotCommAlarm != null)
            {
                children.Add(m_robotCommAlarm);
            }

            if (m_robotAlarm != null)
            {
                children.Add(m_robotAlarm);
            }

            base.GetChildren(context, children);
        }
            
        /// <remarks />
        protected override BaseInstanceState FindChild(
            ISystemContext context,
            QualifiedName browseName,
            bool createOrReplace,
            BaseInstanceState replacement)
        {
            if (QualifiedName.IsNull(browseName))
            {
                return null;
            }

            BaseInstanceState instance = null;

            switch (browseName.Name)
            {
                case Oven.BrowseNames.robotCommAlarm:
                {
                    if (createOrReplace)
                    {
                        if (robotCommAlarm == null)
                        {
                            if (replacement == null)
                            {
                                robotCommAlarm = new PropertyState<bool>(this);
                            }
                            else
                            {
                                robotCommAlarm = (PropertyState<bool>)replacement;
                            }
                        }
                    }

                    instance = robotCommAlarm;
                    break;
                }

                case Oven.BrowseNames.robotAlarm:
                {
                    if (createOrReplace)
                    {
                        if (robotAlarm == null)
                        {
                            if (replacement == null)
                            {
                                robotAlarm = new PropertyState<bool>(this);
                            }
                            else
                            {
                                robotAlarm = (PropertyState<bool>)replacement;
                            }
                        }
                    }

                    instance = robotAlarm;
                    break;
                }
            }

            if (instance != null)
            {
                return instance;
            }

            return base.FindChild(context, browseName, createOrReplace, replacement);
        }
        #endregion

        #region Private Fields
        private PropertyState<bool> m_robotCommAlarm;
        private PropertyState<bool> m_robotAlarm;
        #endregion
    }
    #endif
    #endregion

    #region TransferState Class
    #if (!OPCUA_EXCLUDE_TransferState)
    /// <remarks />
    /// <exclude />
    [System.CodeDom.Compiler.GeneratedCodeAttribute("Opc.Ua.ModelCompiler", "1.0.0.0")]
    public partial class TransferState : BaseObjectState
    {
        #region Constructors
        /// <remarks />
        public TransferState(NodeState parent) : base(parent)
        {
        }

        /// <remarks />
        protected override NodeId GetDefaultTypeDefinitionId(NamespaceTable namespaceUris)
        {
            return Opc.Ua.NodeId.Create(Oven.ObjectTypes.TransferType, Oven.Namespaces.Oven, namespaceUris);
        }

        #if (!OPCUA_EXCLUDE_InitializationStrings)
        /// <remarks />
        protected override void Initialize(ISystemContext context)
        {
            base.Initialize(context);
            Initialize(context, InitializationString);
            InitializeOptionalChildren(context);
        }

        /// <remarks />
        protected override void Initialize(ISystemContext context, NodeState source)
        {
            InitializeOptionalChildren(context);
            base.Initialize(context, source);
        }

        /// <remarks />
        protected override void InitializeOptionalChildren(ISystemContext context)
        {
            base.InitializeOptionalChildren(context);
        }

        #region Initialization String
        private const string InitializationString =
           "AQAAABoAAABodHRwOi8vb3BjLXVhLm9yZy9VQS9PdmVuL/////+EYIACAQAAAAEAFAAAAFRyYW5zZmVy" +
           "VHlwZUluc3RhbmNlAQErAQEBKwErAQAAAf////8DAAAABGDACgEAAAAFAAAAU3RhdGUBAAUAAABzdGF0" +
           "ZQEBLAEALwEBJQEsAQAA/////wIAAAAVYIkKAgAAAAEABQAAAHN0YXRlAQEtAQAuAEQtAQAAAAX/////" +
           "AQH/////AAAAABVgiQoCAAAAAQAOAAAAcm9ib3RTYWZlU3RhdGUBAS4BAC4ARC4BAAAAAf////8BAf//" +
           "//8AAAAABGDACgEAAAAFAAAAQWxhcm0BAAUAAABhbGFybQEBLwEALwEBKAEvAQAA/////wIAAAAVYIkK" +
           "AgAAAAEADgAAAHJvYm90Q29tbUFsYXJtAQEwAQAuAEQwAQAAAAH/////AQH/////AAAAABVgiQoCAAAA" +
           "AQAKAAAAcm9ib3RBbGFybQEBMQEALgBEMQEAAAAB/////wEB/////wAAAACEYIAKAQAAAAEACgAAAFNp" +
           "bXVsYXRpb24BATIBAC8BAQEAMgEAAAH/////CwAAABVgiQoCAAAAAAAMAAAAQ3VycmVudFN0YXRlAQEz" +
           "AQAvAQDICjMBAAAAFf////8BAf////8CAAAAFWCJCgIAAAAAAAIAAABJZAEBNAEALgBENAEAAAAR////" +
           "/wEB/////wAAAAAVYIkKAgAAAAAABgAAAE51bWJlcgEBNgEALgBENgEAAAAH/////wEB/////wAAAAAV" +
           "YIkKAgAAAAAADgAAAExhc3RUcmFuc2l0aW9uAQE4AQAvAQDPCjgBAAAAFf////8BAf////8DAAAAFWCJ" +
           "CgIAAAAAAAIAAABJZAEBOQEALgBEOQEAAAAR/////wEB/////wAAAAAVYIkKAgAAAAAABgAAAE51bWJl" +
           "cgEBOwEALgBEOwEAAAAH/////wEB/////wAAAAAVYIkKAgAAAAAADgAAAFRyYW5zaXRpb25UaW1lAQE8" +
           "AQAuAEQ8AQAAAQAmAf////8BAf////8AAAAAFWCJCgIAAAAAAAkAAABEZWxldGFibGUBAUABAC4AREAB" +
           "AAAAAf////8BAf////8AAAAAFWCJCgIAAAAAAAoAAABBdXRvRGVsZXRlAQFBAQAuAERBAQAAAAH/////" +
           "AQH/////AAAAABVgiQoCAAAAAAAMAAAAUmVjeWNsZUNvdW50AQFCAQAuAERCAQAAAAb/////AQH/////" +
           "AAAAADVgiQoCAAAAAQAKAAAAVXBkYXRlUmF0ZQEBUQEDAAAAACYAAABUaGUgcmF0ZSBhdCB3aGljaCB0" +
           "aGUgc2ltdWxhdGlvbiBydW5zLgAuAERRAQAAAAf/////AwP/////AAAAACRhggoEAAAAAQAFAAAAU3Rh" +
           "cnQBAVIBAwAAAABLAAAAQ2F1c2VzIHRoZSBQcm9ncmFtIHRvIHRyYW5zaXRpb24gZnJvbSB0aGUgUmVh" +
           "ZHkgc3RhdGUgdG8gdGhlIFJ1bm5pbmcgc3RhdGUuAC8BAT4AUgEAAAEB/////wAAAAAkYYIKBAAAAAEA" +
           "BwAAAFN1c3BlbmQBAVMBAwAAAABPAAAAQ2F1c2VzIHRoZSBQcm9ncmFtIHRvIHRyYW5zaXRpb24gZnJv" +
           "bSB0aGUgUnVubmluZyBzdGF0ZSB0byB0aGUgU3VzcGVuZGVkIHN0YXRlLgAvAQE/AFMBAAABAf////8A" +
           "AAAAJGGCCgQAAAABAAYAAABSZXN1bWUBAVQBAwAAAABPAAAAQ2F1c2VzIHRoZSBQcm9ncmFtIHRvIHRy" +
           "YW5zaXRpb24gZnJvbSB0aGUgU3VzcGVuZGVkIHN0YXRlIHRvIHRoZSBSdW5uaW5nIHN0YXRlLgAvAQFA" +
           "AFQBAAABAf////8AAAAAJGGCCgQAAAABAAQAAABIYWx0AQFVAQMAAAAAYAAAAENhdXNlcyB0aGUgUHJv" +
           "Z3JhbSB0byB0cmFuc2l0aW9uIGZyb20gdGhlIFJlYWR5LCBSdW5uaW5nIG9yIFN1c3BlbmRlZCBzdGF0" +
           "ZSB0byB0aGUgSGFsdGVkIHN0YXRlLgAvAQFBAFUBAAABAf////8AAAAAJGGCCgQAAAABAAUAAABSZXNl" +
           "dAEBVgEDAAAAAEoAAABDYXVzZXMgdGhlIFByb2dyYW0gdG8gdHJhbnNpdGlvbiBmcm9tIHRoZSBIYWx0" +
           "ZWQgc3RhdGUgdG8gdGhlIFJlYWR5IHN0YXRlLgAvAQFCAFYBAAABAf////8AAAAA";
        #endregion
        #endif
        #endregion

        #region Public Properties
        /// <remarks />
        public TransferStateState State
        {
            get
            {
                return m_state;
            }

            set
            {
                if (!Object.ReferenceEquals(m_state, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_state = value;
            }
        }

        /// <remarks />
        public TransferAlarmState Alarm
        {
            get
            {
                return m_alarm;
            }

            set
            {
                if (!Object.ReferenceEquals(m_alarm, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_alarm = value;
            }
        }

        /// <remarks />
        public BakingStateMachineState Simulation
        {
            get
            {
                return m_simulation;
            }

            set
            {
                if (!Object.ReferenceEquals(m_simulation, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_simulation = value;
            }
        }
        #endregion

        #region Overridden Methods
        /// <remarks />
        public override void GetChildren(
            ISystemContext context,
            IList<BaseInstanceState> children)
        {
            if (m_state != null)
            {
                children.Add(m_state);
            }

            if (m_alarm != null)
            {
                children.Add(m_alarm);
            }

            if (m_simulation != null)
            {
                children.Add(m_simulation);
            }

            base.GetChildren(context, children);
        }
            
        /// <remarks />
        protected override BaseInstanceState FindChild(
            ISystemContext context,
            QualifiedName browseName,
            bool createOrReplace,
            BaseInstanceState replacement)
        {
            if (QualifiedName.IsNull(browseName))
            {
                return null;
            }

            BaseInstanceState instance = null;

            switch (browseName.Name)
            {
                case Oven.BrowseNames.State:
                {
                    if (createOrReplace)
                    {
                        if (State == null)
                        {
                            if (replacement == null)
                            {
                                State = new TransferStateState(this);
                            }
                            else
                            {
                                State = (TransferStateState)replacement;
                            }
                        }
                    }

                    instance = State;
                    break;
                }

                case Oven.BrowseNames.Alarm:
                {
                    if (createOrReplace)
                    {
                        if (Alarm == null)
                        {
                            if (replacement == null)
                            {
                                Alarm = new TransferAlarmState(this);
                            }
                            else
                            {
                                Alarm = (TransferAlarmState)replacement;
                            }
                        }
                    }

                    instance = Alarm;
                    break;
                }

                case Oven.BrowseNames.Simulation:
                {
                    if (createOrReplace)
                    {
                        if (Simulation == null)
                        {
                            if (replacement == null)
                            {
                                Simulation = new BakingStateMachineState(this);
                            }
                            else
                            {
                                Simulation = (BakingStateMachineState)replacement;
                            }
                        }
                    }

                    instance = Simulation;
                    break;
                }
            }

            if (instance != null)
            {
                return instance;
            }

            return base.FindChild(context, browseName, createOrReplace, replacement);
        }
        #endregion

        #region Private Fields
        private TransferStateState m_state;
        private TransferAlarmState m_alarm;
        private BakingStateMachineState m_simulation;
        #endregion
    }
    #endif
    #endregion

    #region OvenState Class
    #if (!OPCUA_EXCLUDE_OvenState)
    /// <remarks />
    /// <exclude />
    [System.CodeDom.Compiler.GeneratedCodeAttribute("Opc.Ua.ModelCompiler", "1.0.0.0")]
    public partial class OvenState : BaseObjectState
    {
        #region Constructors
        /// <remarks />
        public OvenState(NodeState parent) : base(parent)
        {
        }

        /// <remarks />
        protected override NodeId GetDefaultTypeDefinitionId(NamespaceTable namespaceUris)
        {
            return Opc.Ua.NodeId.Create(Oven.ObjectTypes.OvenType, Oven.Namespaces.Oven, namespaceUris);
        }

        #if (!OPCUA_EXCLUDE_InitializationStrings)
        /// <remarks />
        protected override void Initialize(ISystemContext context)
        {
            base.Initialize(context);
            Initialize(context, InitializationString);
            InitializeOptionalChildren(context);
        }

        /// <remarks />
        protected override void Initialize(ISystemContext context, NodeState source)
        {
            InitializeOptionalChildren(context);
            base.Initialize(context, source);
        }

        /// <remarks />
        protected override void InitializeOptionalChildren(ISystemContext context)
        {
            base.InitializeOptionalChildren(context);
        }

        #region Initialization String
        private const string InitializationString =
           "AQAAABoAAABodHRwOi8vb3BjLXVhLm9yZy9VQS9PdmVuL/////+EYIACAQAAAAEAEAAAAE92ZW5UeXBl" +
           "SW5zdGFuY2UBAVcBAQFXAVcBAAAB/////wYAAAAEYMAKAQAAAAcAAABDYXZpdHkxAQAIAAAAQ2F2aXR5" +
           "IzEBAVgBAC8BAW8AWAEAAP////8FAAAABGDACgEAAAAFAAAAU3RhdGUBAAUAAABzdGF0ZQEBWQEALwEB" +
           "RABZAQAA/////wUAAAAVYIkKAgAAAAEACQAAAGRvb3JTdGF0ZQEBWgEALgBEWgEAAAAF/////wEB////" +
           "/wAAAAAVYIkKAgAAAAEACgAAAGR3ZWxsU3RhdGUBAVsBAC4ARFsBAAAABf////8BAf////8AAAAAFWCJ" +
           "CgIAAAABABAAAABwbGF0ZUhlYXRlclN0YXRlAQFcAQAuAERcAQAAAAX/////AQH/////AAAAABVgiQoC" +
           "AAAAAQAFAAAAc3RhdGUBAV0BAC4ARF0BAAAABf////8BAf////8AAAAAFWCJCgIAAAABABIAAAB2YWN1" +
           "dW1CcmVha2VyU3RhdGUBAV4BAC4ARF4BAAAABf////8BAf////8AAAAABGDACgEAAAAGAAAAUGFyYW1z" +
           "AQAGAAAAcGFyYW1zAQFfAQAvAQFKAF8BAAD/////EgAAABVgiQoCAAAAAQARAAAAY3ljbGVCbG93UHJl" +
           "c3N1cmUBAWABAC4ARGABAAAAB/////8BAf////8AAAAAFWCJCgIAAAABAA0AAABjeWNsZUJsb3dUaW1l" +
           "AQFhAQAuAERhAQAAAAf/////AQH/////AAAAABVgiQoCAAAAAQANAAAAY3ljbGVIb2xkVGltZQEBYgEA" +
           "LgBEYgEAAAAH/////wEB/////wAAAAAVYIkKAgAAAAEADQAAAGN5Y2xlSW50ZXJ2YWwBAWMBAC4ARGMB" +
           "AAAAB/////8BAf////8AAAAAFWCJCgIAAAABAAoAAABjeWNsZVRpbWVzAQFkAQAuAERkAQAAAAf/////" +
           "AQH/////AAAAABVgiQoCAAAAAQAHAAAAbWF4VGVtcAEBZQEALgBEZQEAAAAL/////wEB/////wAAAAAV" +
           "YIkKAgAAAAEABwAAAG1pblRlbXABAWYBAC4ARGYBAAAAC/////8BAf////8AAAAAFWCJCgIAAAABABMA" +
           "AABwcmVoZWF0Qmxvd1ByZXNzdXJlAQFnAQAuAERnAQAAAAf/////AQH/////AAAAABVgiQoCAAAAAQAP" +
           "AAAAcHJlaGVhdFB1bXBUaW1lAQFoAQAuAERoAQAAAAf/////AQH/////AAAAABVgiQoCAAAAAQALAAAA" +
           "cHJlaGVhdFRpbWUBAWkBAC4ARGkBAAAAB/////8BAf////8AAAAAFWCJCgIAAAABAAcAAABzZXRUZW1w" +
           "AQFqAQAuAERqAQAAAAv/////AQH/////AAAAABVgiQoCAAAAAQAHAAAAdmFjdXVtQQEBawEALgBEawEA" +
           "AAAH/////wEB/////wAAAAAVYIkKAgAAAAEABwAAAHZhY3V1bUIBAWwBAC4ARGwBAAAAB/////8BAf//" +
           "//8AAAAAFWCJCgIAAAABABUAAAB2YWN1dW1CcmVha2VyUHJlc3N1cmUBAW0BAC4ARG0BAAAAB/////8B" +
           "Af////8AAAAAFWCJCgIAAAABABEAAAB2YWN1dW1CcmVha2VyVGltZQEBbgEALgBEbgEAAAAH/////wEB" +
           "/////wAAAAAVYIkKAgAAAAEADgAAAHZhY3V1bUhvbGRUaW1lAQFvAQAuAERvAQAAAAf/////AQH/////" +
           "AAAAABVgiQoCAAAAAQAPAAAAdmFjdXVtUHVtcFRpbWVBAQFwAQAuAERwAQAAAAf/////AQH/////AAAA" +
           "ABVgiQoCAAAAAQAPAAAAdmFjdXVtUHVtcFRpbWVCAQFxAQAuAERxAQAAAAf/////AQH/////AAAAAARg" +
           "wAoBAAAABAAAAERhdGEBAAQAAABkYXRhAQFyAQAvAQFdAHIBAAD/////BAAAABVgiQoCAAAAAQALAAAA" +
           "Y3VycmVudFRlbXABAXMBAC4ARHMBAAAAC/////8BAf////8AAAAAFWCJCgIAAAABAAoAAABwYXRyb2xU" +
           "ZW1wAQF0AQAuAER0AQAAAAv/////AQH/////AAAAABVgiQoCAAAAAQALAAAAcnVubmluZ1RpbWUBAXUB" +
           "AC4ARHUBAAAAB/////8BAf////8AAAAAFWCJCgIAAAABAAYAAAB2YWN1dW0BAXYBAC4ARHYBAAAAB///" +
           "//8BAf////8AAAAABGDACgEAAAAJAAAAQWxhcm1EYXRhAQAJAAAAYWxhcm1EYXRhAQF3AQAvAQFiAHcB" +
           "AAD/////AwAAABVgiQoCAAAAAQANAAAAbGVmdFRlbXBBbGFybQEBeAEALgBEeAEAAAAL/////wEB////" +
           "/wAAAAAVYIkKAgAAAAEADgAAAHJpZ2h0VGVtcEFsYXJtAQF5AQAuAER5AQAAAAv/////AQH/////AAAA" +
           "ABVgiQoCAAAAAQAQAAAAdmFjdXVtQWxhcm1WYWx1ZQEBegEALgBEegEAAAAL/////wEB/////wAAAAAE" +
           "YMAKAQAAAAUAAABBbGFybQEABQAAAGFsYXJtAQF7AQAvAQFmAHsBAAD/////CAAAABVgiQoCAAAAAQAJ" +
           "AAAAZG9vckFsYXJtAQF8AQAuAER8AQAAAAH/////AQH/////AAAAABVgiQoCAAAAAQARAAAAbGVmdE1l" +
           "Y2hUZW1wQWxhcm0BAX0BAC4ARH0BAAAAAf////8BAf////8AAAAAFWCJCgIAAAABABQAAABsZWZ0UGxh" +
           "dGVEZXRlY3RBbGFybQEBfgEALgBEfgEAAAAB/////wEB/////wAAAAAVYIkKAgAAAAEAEgAAAHJpZ2h0" +
           "TWVjaFRlbXBBbGFybQEBfwEALgBEfwEAAAAB/////wEB/////wAAAAAVYIkKAgAAAAEAFQAAAHJpZ2h0" +
           "UGxhdGVEZXRlY3RBbGFybQEBgAEALgBEgAEAAAAB/////wEB/////wAAAAAVYIkKAgAAAAEACwAAAHZh" +
           "Y3V1bUFsYXJtAQGBAQAuAESBAQAAAAH/////AQH/////AAAAABVgiQoCAAAAAQASAAAAdmFjdXVtQnJl" +
           "YWtlckFsYXJtAQGCAQAuAESCAQAAAAH/////AQH/////AAAAABVgiQoCAAAAAQARAAAAdmFjdXVtR2F1" +
           "Z2UxQWxhcm0BAYMBAC4ARIMBAAAAAf////8BAf////8AAAAABGDACgEAAAAHAAAAQ2F2aXR5MgEACAAA" +
           "AENhdml0eSMyAQGEAQAvAQFvAIQBAAD/////BQAAAARgwAoBAAAABQAAAFN0YXRlAQAFAAAAc3RhdGUB" +
           "AYUBAC8BAUQAhQEAAP////8FAAAAFWCJCgIAAAABAAkAAABkb29yU3RhdGUBAYYBAC4ARIYBAAAABf//" +
           "//8BAf////8AAAAAFWCJCgIAAAABAAoAAABkd2VsbFN0YXRlAQGHAQAuAESHAQAAAAX/////AQH/////" +
           "AAAAABVgiQoCAAAAAQAQAAAAcGxhdGVIZWF0ZXJTdGF0ZQEBiAEALgBEiAEAAAAF/////wEB/////wAA" +
           "AAAVYIkKAgAAAAEABQAAAHN0YXRlAQGJAQAuAESJAQAAAAX/////AQH/////AAAAABVgiQoCAAAAAQAS" +
           "AAAAdmFjdXVtQnJlYWtlclN0YXRlAQGKAQAuAESKAQAAAAX/////AQH/////AAAAAARgwAoBAAAABgAA" +
           "AFBhcmFtcwEABgAAAHBhcmFtcwEBiwEALwEBSgCLAQAA/////xIAAAAVYIkKAgAAAAEAEQAAAGN5Y2xl" +
           "Qmxvd1ByZXNzdXJlAQGMAQAuAESMAQAAAAf/////AQH/////AAAAABVgiQoCAAAAAQANAAAAY3ljbGVC" +
           "bG93VGltZQEBjQEALgBEjQEAAAAH/////wEB/////wAAAAAVYIkKAgAAAAEADQAAAGN5Y2xlSG9sZFRp" +
           "bWUBAY4BAC4ARI4BAAAAB/////8BAf////8AAAAAFWCJCgIAAAABAA0AAABjeWNsZUludGVydmFsAQGP" +
           "AQAuAESPAQAAAAf/////AQH/////AAAAABVgiQoCAAAAAQAKAAAAY3ljbGVUaW1lcwEBkAEALgBEkAEA" +
           "AAAH/////wEB/////wAAAAAVYIkKAgAAAAEABwAAAG1heFRlbXABAZEBAC4ARJEBAAAAC/////8BAf//" +
           "//8AAAAAFWCJCgIAAAABAAcAAABtaW5UZW1wAQGSAQAuAESSAQAAAAv/////AQH/////AAAAABVgiQoC" +
           "AAAAAQATAAAAcHJlaGVhdEJsb3dQcmVzc3VyZQEBkwEALgBEkwEAAAAH/////wEB/////wAAAAAVYIkK" +
           "AgAAAAEADwAAAHByZWhlYXRQdW1wVGltZQEBlAEALgBElAEAAAAH/////wEB/////wAAAAAVYIkKAgAA" +
           "AAEACwAAAHByZWhlYXRUaW1lAQGVAQAuAESVAQAAAAf/////AQH/////AAAAABVgiQoCAAAAAQAHAAAA" +
           "c2V0VGVtcAEBlgEALgBElgEAAAAL/////wEB/////wAAAAAVYIkKAgAAAAEABwAAAHZhY3V1bUEBAZcB" +
           "AC4ARJcBAAAAB/////8BAf////8AAAAAFWCJCgIAAAABAAcAAAB2YWN1dW1CAQGYAQAuAESYAQAAAAf/" +
           "////AQH/////AAAAABVgiQoCAAAAAQAVAAAAdmFjdXVtQnJlYWtlclByZXNzdXJlAQGZAQAuAESZAQAA" +
           "AAf/////AQH/////AAAAABVgiQoCAAAAAQARAAAAdmFjdXVtQnJlYWtlclRpbWUBAZoBAC4ARJoBAAAA" +
           "B/////8BAf////8AAAAAFWCJCgIAAAABAA4AAAB2YWN1dW1Ib2xkVGltZQEBmwEALgBEmwEAAAAH////" +
           "/wEB/////wAAAAAVYIkKAgAAAAEADwAAAHZhY3V1bVB1bXBUaW1lQQEBnAEALgBEnAEAAAAH/////wEB" +
           "/////wAAAAAVYIkKAgAAAAEADwAAAHZhY3V1bVB1bXBUaW1lQgEBnQEALgBEnQEAAAAH/////wEB////" +
           "/wAAAAAEYMAKAQAAAAQAAABEYXRhAQAEAAAAZGF0YQEBngEALwEBXQCeAQAA/////wQAAAAVYIkKAgAA" +
           "AAEACwAAAGN1cnJlbnRUZW1wAQGfAQAuAESfAQAAAAv/////AQH/////AAAAABVgiQoCAAAAAQAKAAAA" +
           "cGF0cm9sVGVtcAEBoAEALgBEoAEAAAAL/////wEB/////wAAAAAVYIkKAgAAAAEACwAAAHJ1bm5pbmdU" +
           "aW1lAQGhAQAuAEShAQAAAAf/////AQH/////AAAAABVgiQoCAAAAAQAGAAAAdmFjdXVtAQGiAQAuAESi" +
           "AQAAAAf/////AQH/////AAAAAARgwAoBAAAACQAAAEFsYXJtRGF0YQEACQAAAGFsYXJtRGF0YQEBowEA" +
           "LwEBYgCjAQAA/////wMAAAAVYIkKAgAAAAEADQAAAGxlZnRUZW1wQWxhcm0BAaQBAC4ARKQBAAAAC///" +
           "//8BAf////8AAAAAFWCJCgIAAAABAA4AAAByaWdodFRlbXBBbGFybQEBpQEALgBEpQEAAAAL/////wEB" +
           "/////wAAAAAVYIkKAgAAAAEAEAAAAHZhY3V1bUFsYXJtVmFsdWUBAaYBAC4ARKYBAAAAC/////8BAf//" +
           "//8AAAAABGDACgEAAAAFAAAAQWxhcm0BAAUAAABhbGFybQEBpwEALwEBZgCnAQAA/////wgAAAAVYIkK" +
           "AgAAAAEACQAAAGRvb3JBbGFybQEBqAEALgBEqAEAAAAB/////wEB/////wAAAAAVYIkKAgAAAAEAEQAA" +
           "AGxlZnRNZWNoVGVtcEFsYXJtAQGpAQAuAESpAQAAAAH/////AQH/////AAAAABVgiQoCAAAAAQAUAAAA" +
           "bGVmdFBsYXRlRGV0ZWN0QWxhcm0BAaoBAC4ARKoBAAAAAf////8BAf////8AAAAAFWCJCgIAAAABABIA" +
           "AAByaWdodE1lY2hUZW1wQWxhcm0BAasBAC4ARKsBAAAAAf////8BAf////8AAAAAFWCJCgIAAAABABUA" +
           "AAByaWdodFBsYXRlRGV0ZWN0QWxhcm0BAawBAC4ARKwBAAAAAf////8BAf////8AAAAAFWCJCgIAAAAB" +
           "AAsAAAB2YWN1dW1BbGFybQEBrQEALgBErQEAAAAB/////wEB/////wAAAAAVYIkKAgAAAAEAEgAAAHZh" +
           "Y3V1bUJyZWFrZXJBbGFybQEBrgEALgBErgEAAAAB/////wEB/////wAAAAAVYIkKAgAAAAEAEQAAAHZh" +
           "Y3V1bUdhdWdlMUFsYXJtAQGvAQAuAESvAQAAAAH/////AQH/////AAAAAARgwAoBAAAABwAAAENhdml0" +
           "eTMBAAgAAABDYXZpdHkjMwEBsAEALwEBbwCwAQAA/////wUAAAAEYMAKAQAAAAUAAABTdGF0ZQEABQAA" +
           "AHN0YXRlAQGxAQAvAQFEALEBAAD/////BQAAABVgiQoCAAAAAQAJAAAAZG9vclN0YXRlAQGyAQAuAESy" +
           "AQAAAAX/////AQH/////AAAAABVgiQoCAAAAAQAKAAAAZHdlbGxTdGF0ZQEBswEALgBEswEAAAAF////" +
           "/wEB/////wAAAAAVYIkKAgAAAAEAEAAAAHBsYXRlSGVhdGVyU3RhdGUBAbQBAC4ARLQBAAAABf////8B" +
           "Af////8AAAAAFWCJCgIAAAABAAUAAABzdGF0ZQEBtQEALgBEtQEAAAAF/////wEB/////wAAAAAVYIkK" +
           "AgAAAAEAEgAAAHZhY3V1bUJyZWFrZXJTdGF0ZQEBtgEALgBEtgEAAAAF/////wEB/////wAAAAAEYMAK" +
           "AQAAAAYAAABQYXJhbXMBAAYAAABwYXJhbXMBAbcBAC8BAUoAtwEAAP////8SAAAAFWCJCgIAAAABABEA" +
           "AABjeWNsZUJsb3dQcmVzc3VyZQEBuAEALgBEuAEAAAAH/////wEB/////wAAAAAVYIkKAgAAAAEADQAA" +
           "AGN5Y2xlQmxvd1RpbWUBAbkBAC4ARLkBAAAAB/////8BAf////8AAAAAFWCJCgIAAAABAA0AAABjeWNs" +
           "ZUhvbGRUaW1lAQG6AQAuAES6AQAAAAf/////AQH/////AAAAABVgiQoCAAAAAQANAAAAY3ljbGVJbnRl" +
           "cnZhbAEBuwEALgBEuwEAAAAH/////wEB/////wAAAAAVYIkKAgAAAAEACgAAAGN5Y2xlVGltZXMBAbwB" +
           "AC4ARLwBAAAAB/////8BAf////8AAAAAFWCJCgIAAAABAAcAAABtYXhUZW1wAQG9AQAuAES9AQAAAAv/" +
           "////AQH/////AAAAABVgiQoCAAAAAQAHAAAAbWluVGVtcAEBvgEALgBEvgEAAAAL/////wEB/////wAA" +
           "AAAVYIkKAgAAAAEAEwAAAHByZWhlYXRCbG93UHJlc3N1cmUBAb8BAC4ARL8BAAAAB/////8BAf////8A" +
           "AAAAFWCJCgIAAAABAA8AAABwcmVoZWF0UHVtcFRpbWUBAcABAC4ARMABAAAAB/////8BAf////8AAAAA" +
           "FWCJCgIAAAABAAsAAABwcmVoZWF0VGltZQEBwQEALgBEwQEAAAAH/////wEB/////wAAAAAVYIkKAgAA" +
           "AAEABwAAAHNldFRlbXABAcIBAC4ARMIBAAAAC/////8BAf////8AAAAAFWCJCgIAAAABAAcAAAB2YWN1" +
           "dW1BAQHDAQAuAETDAQAAAAf/////AQH/////AAAAABVgiQoCAAAAAQAHAAAAdmFjdXVtQgEBxAEALgBE" +
           "xAEAAAAH/////wEB/////wAAAAAVYIkKAgAAAAEAFQAAAHZhY3V1bUJyZWFrZXJQcmVzc3VyZQEBxQEA" +
           "LgBExQEAAAAH/////wEB/////wAAAAAVYIkKAgAAAAEAEQAAAHZhY3V1bUJyZWFrZXJUaW1lAQHGAQAu" +
           "AETGAQAAAAf/////AQH/////AAAAABVgiQoCAAAAAQAOAAAAdmFjdXVtSG9sZFRpbWUBAccBAC4ARMcB" +
           "AAAAB/////8BAf////8AAAAAFWCJCgIAAAABAA8AAAB2YWN1dW1QdW1wVGltZUEBAcgBAC4ARMgBAAAA" +
           "B/////8BAf////8AAAAAFWCJCgIAAAABAA8AAAB2YWN1dW1QdW1wVGltZUIBAckBAC4ARMkBAAAAB///" +
           "//8BAf////8AAAAABGDACgEAAAAEAAAARGF0YQEABAAAAGRhdGEBAcoBAC8BAV0AygEAAP////8EAAAA" +
           "FWCJCgIAAAABAAsAAABjdXJyZW50VGVtcAEBywEALgBEywEAAAAL/////wEB/////wAAAAAVYIkKAgAA" +
           "AAEACgAAAHBhdHJvbFRlbXABAcwBAC4ARMwBAAAAC/////8BAf////8AAAAAFWCJCgIAAAABAAsAAABy" +
           "dW5uaW5nVGltZQEBzQEALgBEzQEAAAAH/////wEB/////wAAAAAVYIkKAgAAAAEABgAAAHZhY3V1bQEB" +
           "zgEALgBEzgEAAAAH/////wEB/////wAAAAAEYMAKAQAAAAkAAABBbGFybURhdGEBAAkAAABhbGFybURh" +
           "dGEBAc8BAC8BAWIAzwEAAP////8DAAAAFWCJCgIAAAABAA0AAABsZWZ0VGVtcEFsYXJtAQHQAQAuAETQ" +
           "AQAAAAv/////AQH/////AAAAABVgiQoCAAAAAQAOAAAAcmlnaHRUZW1wQWxhcm0BAdEBAC4ARNEBAAAA" +
           "C/////8BAf////8AAAAAFWCJCgIAAAABABAAAAB2YWN1dW1BbGFybVZhbHVlAQHSAQAuAETSAQAAAAv/" +
           "////AQH/////AAAAAARgwAoBAAAABQAAAEFsYXJtAQAFAAAAYWxhcm0BAdMBAC8BAWYA0wEAAP////8I" +
           "AAAAFWCJCgIAAAABAAkAAABkb29yQWxhcm0BAdQBAC4ARNQBAAAAAf////8BAf////8AAAAAFWCJCgIA" +
           "AAABABEAAABsZWZ0TWVjaFRlbXBBbGFybQEB1QEALgBE1QEAAAAB/////wEB/////wAAAAAVYIkKAgAA" +
           "AAEAFAAAAGxlZnRQbGF0ZURldGVjdEFsYXJtAQHWAQAuAETWAQAAAAH/////AQH/////AAAAABVgiQoC" +
           "AAAAAQASAAAAcmlnaHRNZWNoVGVtcEFsYXJtAQHXAQAuAETXAQAAAAH/////AQH/////AAAAABVgiQoC" +
           "AAAAAQAVAAAAcmlnaHRQbGF0ZURldGVjdEFsYXJtAQHYAQAuAETYAQAAAAH/////AQH/////AAAAABVg" +
           "iQoCAAAAAQALAAAAdmFjdXVtQWxhcm0BAdkBAC4ARNkBAAAAAf////8BAf////8AAAAAFWCJCgIAAAAB" +
           "ABIAAAB2YWN1dW1CcmVha2VyQWxhcm0BAdoBAC4ARNoBAAAAAf////8BAf////8AAAAAFWCJCgIAAAAB" +
           "ABEAAAB2YWN1dW1HYXVnZTFBbGFybQEB2wEALgBE2wEAAAAB/////wEB/////wAAAAAEYMAKAQAAAAcA" +
           "AABDYXZpdHk0AQAIAAAAQ2F2aXR5IzQBAdwBAC8BAW8A3AEAAP////8FAAAABGDACgEAAAAFAAAAU3Rh" +
           "dGUBAAUAAABzdGF0ZQEB3QEALwEBRADdAQAA/////wUAAAAVYIkKAgAAAAEACQAAAGRvb3JTdGF0ZQEB" +
           "3gEALgBE3gEAAAAF/////wEB/////wAAAAAVYIkKAgAAAAEACgAAAGR3ZWxsU3RhdGUBAd8BAC4ARN8B" +
           "AAAABf////8BAf////8AAAAAFWCJCgIAAAABABAAAABwbGF0ZUhlYXRlclN0YXRlAQHgAQAuAETgAQAA" +
           "AAX/////AQH/////AAAAABVgiQoCAAAAAQAFAAAAc3RhdGUBAeEBAC4AROEBAAAABf////8BAf////8A" +
           "AAAAFWCJCgIAAAABABIAAAB2YWN1dW1CcmVha2VyU3RhdGUBAeIBAC4AROIBAAAABf////8BAf////8A" +
           "AAAABGDACgEAAAAGAAAAUGFyYW1zAQAGAAAAcGFyYW1zAQHjAQAvAQFKAOMBAAD/////EgAAABVgiQoC" +
           "AAAAAQARAAAAY3ljbGVCbG93UHJlc3N1cmUBAeQBAC4AROQBAAAAB/////8BAf////8AAAAAFWCJCgIA" +
           "AAABAA0AAABjeWNsZUJsb3dUaW1lAQHlAQAuAETlAQAAAAf/////AQH/////AAAAABVgiQoCAAAAAQAN" +
           "AAAAY3ljbGVIb2xkVGltZQEB5gEALgBE5gEAAAAH/////wEB/////wAAAAAVYIkKAgAAAAEADQAAAGN5" +
           "Y2xlSW50ZXJ2YWwBAecBAC4AROcBAAAAB/////8BAf////8AAAAAFWCJCgIAAAABAAoAAABjeWNsZVRp" +
           "bWVzAQHoAQAuAEToAQAAAAf/////AQH/////AAAAABVgiQoCAAAAAQAHAAAAbWF4VGVtcAEB6QEALgBE" +
           "6QEAAAAL/////wEB/////wAAAAAVYIkKAgAAAAEABwAAAG1pblRlbXABAeoBAC4AROoBAAAAC/////8B" +
           "Af////8AAAAAFWCJCgIAAAABABMAAABwcmVoZWF0Qmxvd1ByZXNzdXJlAQHrAQAuAETrAQAAAAf/////" +
           "AQH/////AAAAABVgiQoCAAAAAQAPAAAAcHJlaGVhdFB1bXBUaW1lAQHsAQAuAETsAQAAAAf/////AQH/" +
           "////AAAAABVgiQoCAAAAAQALAAAAcHJlaGVhdFRpbWUBAe0BAC4ARO0BAAAAB/////8BAf////8AAAAA" +
           "FWCJCgIAAAABAAcAAABzZXRUZW1wAQHuAQAuAETuAQAAAAv/////AQH/////AAAAABVgiQoCAAAAAQAH" +
           "AAAAdmFjdXVtQQEB7wEALgBE7wEAAAAH/////wEB/////wAAAAAVYIkKAgAAAAEABwAAAHZhY3V1bUIB" +
           "AfABAC4ARPABAAAAB/////8BAf////8AAAAAFWCJCgIAAAABABUAAAB2YWN1dW1CcmVha2VyUHJlc3N1" +
           "cmUBAfEBAC4ARPEBAAAAB/////8BAf////8AAAAAFWCJCgIAAAABABEAAAB2YWN1dW1CcmVha2VyVGlt" +
           "ZQEB8gEALgBE8gEAAAAH/////wEB/////wAAAAAVYIkKAgAAAAEADgAAAHZhY3V1bUhvbGRUaW1lAQHz" +
           "AQAuAETzAQAAAAf/////AQH/////AAAAABVgiQoCAAAAAQAPAAAAdmFjdXVtUHVtcFRpbWVBAQH0AQAu" +
           "AET0AQAAAAf/////AQH/////AAAAABVgiQoCAAAAAQAPAAAAdmFjdXVtUHVtcFRpbWVCAQH1AQAuAET1" +
           "AQAAAAf/////AQH/////AAAAAARgwAoBAAAABAAAAERhdGEBAAQAAABkYXRhAQH2AQAvAQFdAPYBAAD/" +
           "////BAAAABVgiQoCAAAAAQALAAAAY3VycmVudFRlbXABAfcBAC4ARPcBAAAAC/////8BAf////8AAAAA" +
           "FWCJCgIAAAABAAoAAABwYXRyb2xUZW1wAQH4AQAuAET4AQAAAAv/////AQH/////AAAAABVgiQoCAAAA" +
           "AQALAAAAcnVubmluZ1RpbWUBAfkBAC4ARPkBAAAAB/////8BAf////8AAAAAFWCJCgIAAAABAAYAAAB2" +
           "YWN1dW0BAfoBAC4ARPoBAAAAB/////8BAf////8AAAAABGDACgEAAAAJAAAAQWxhcm1EYXRhAQAJAAAA" +
           "YWxhcm1EYXRhAQH7AQAvAQFiAPsBAAD/////AwAAABVgiQoCAAAAAQANAAAAbGVmdFRlbXBBbGFybQEB" +
           "/AEALgBE/AEAAAAL/////wEB/////wAAAAAVYIkKAgAAAAEADgAAAHJpZ2h0VGVtcEFsYXJtAQH9AQAu" +
           "AET9AQAAAAv/////AQH/////AAAAABVgiQoCAAAAAQAQAAAAdmFjdXVtQWxhcm1WYWx1ZQEB/gEALgBE" +
           "/gEAAAAL/////wEB/////wAAAAAEYMAKAQAAAAUAAABBbGFybQEABQAAAGFsYXJtAQH/AQAvAQFmAP8B" +
           "AAD/////CAAAABVgiQoCAAAAAQAJAAAAZG9vckFsYXJtAQEAAgAuAEQAAgAAAAH/////AQH/////AAAA" +
           "ABVgiQoCAAAAAQARAAAAbGVmdE1lY2hUZW1wQWxhcm0BAQECAC4ARAECAAAAAf////8BAf////8AAAAA" +
           "FWCJCgIAAAABABQAAABsZWZ0UGxhdGVEZXRlY3RBbGFybQEBAgIALgBEAgIAAAAB/////wEB/////wAA" +
           "AAAVYIkKAgAAAAEAEgAAAHJpZ2h0TWVjaFRlbXBBbGFybQEBAwIALgBEAwIAAAAB/////wEB/////wAA" +
           "AAAVYIkKAgAAAAEAFQAAAHJpZ2h0UGxhdGVEZXRlY3RBbGFybQEBBAIALgBEBAIAAAAB/////wEB////" +
           "/wAAAAAVYIkKAgAAAAEACwAAAHZhY3V1bUFsYXJtAQEFAgAuAEQFAgAAAAH/////AQH/////AAAAABVg" +
           "iQoCAAAAAQASAAAAdmFjdXVtQnJlYWtlckFsYXJtAQEGAgAuAEQGAgAAAAH/////AQH/////AAAAABVg" +
           "iQoCAAAAAQARAAAAdmFjdXVtR2F1Z2UxQWxhcm0BAQcCAC4ARAcCAAAAAf////8BAf////8AAAAABGDA" +
           "CgEAAAAHAAAAQ2F2aXR5NQEACAAAAENhdml0eSM1AQEIAgAvAQFvAAgCAAD/////BQAAAARgwAoBAAAA" +
           "BQAAAFN0YXRlAQAFAAAAc3RhdGUBAQkCAC8BAUQACQIAAP////8FAAAAFWCJCgIAAAABAAkAAABkb29y" +
           "U3RhdGUBAQoCAC4ARAoCAAAABf////8BAf////8AAAAAFWCJCgIAAAABAAoAAABkd2VsbFN0YXRlAQEL" +
           "AgAuAEQLAgAAAAX/////AQH/////AAAAABVgiQoCAAAAAQAQAAAAcGxhdGVIZWF0ZXJTdGF0ZQEBDAIA" +
           "LgBEDAIAAAAF/////wEB/////wAAAAAVYIkKAgAAAAEABQAAAHN0YXRlAQENAgAuAEQNAgAAAAX/////" +
           "AQH/////AAAAABVgiQoCAAAAAQASAAAAdmFjdXVtQnJlYWtlclN0YXRlAQEOAgAuAEQOAgAAAAX/////" +
           "AQH/////AAAAAARgwAoBAAAABgAAAFBhcmFtcwEABgAAAHBhcmFtcwEBDwIALwEBSgAPAgAA/////xIA" +
           "AAAVYIkKAgAAAAEAEQAAAGN5Y2xlQmxvd1ByZXNzdXJlAQEQAgAuAEQQAgAAAAf/////AQH/////AAAA" +
           "ABVgiQoCAAAAAQANAAAAY3ljbGVCbG93VGltZQEBEQIALgBEEQIAAAAH/////wEB/////wAAAAAVYIkK" +
           "AgAAAAEADQAAAGN5Y2xlSG9sZFRpbWUBARICAC4ARBICAAAAB/////8BAf////8AAAAAFWCJCgIAAAAB" +
           "AA0AAABjeWNsZUludGVydmFsAQETAgAuAEQTAgAAAAf/////AQH/////AAAAABVgiQoCAAAAAQAKAAAA" +
           "Y3ljbGVUaW1lcwEBFAIALgBEFAIAAAAH/////wEB/////wAAAAAVYIkKAgAAAAEABwAAAG1heFRlbXAB" +
           "ARUCAC4ARBUCAAAAC/////8BAf////8AAAAAFWCJCgIAAAABAAcAAABtaW5UZW1wAQEWAgAuAEQWAgAA" +
           "AAv/////AQH/////AAAAABVgiQoCAAAAAQATAAAAcHJlaGVhdEJsb3dQcmVzc3VyZQEBFwIALgBEFwIA" +
           "AAAH/////wEB/////wAAAAAVYIkKAgAAAAEADwAAAHByZWhlYXRQdW1wVGltZQEBGAIALgBEGAIAAAAH" +
           "/////wEB/////wAAAAAVYIkKAgAAAAEACwAAAHByZWhlYXRUaW1lAQEZAgAuAEQZAgAAAAf/////AQH/" +
           "////AAAAABVgiQoCAAAAAQAHAAAAc2V0VGVtcAEBGgIALgBEGgIAAAAL/////wEB/////wAAAAAVYIkK" +
           "AgAAAAEABwAAAHZhY3V1bUEBARsCAC4ARBsCAAAAB/////8BAf////8AAAAAFWCJCgIAAAABAAcAAAB2" +
           "YWN1dW1CAQEcAgAuAEQcAgAAAAf/////AQH/////AAAAABVgiQoCAAAAAQAVAAAAdmFjdXVtQnJlYWtl" +
           "clByZXNzdXJlAQEdAgAuAEQdAgAAAAf/////AQH/////AAAAABVgiQoCAAAAAQARAAAAdmFjdXVtQnJl" +
           "YWtlclRpbWUBAR4CAC4ARB4CAAAAB/////8BAf////8AAAAAFWCJCgIAAAABAA4AAAB2YWN1dW1Ib2xk" +
           "VGltZQEBHwIALgBEHwIAAAAH/////wEB/////wAAAAAVYIkKAgAAAAEADwAAAHZhY3V1bVB1bXBUaW1l" +
           "QQEBIAIALgBEIAIAAAAH/////wEB/////wAAAAAVYIkKAgAAAAEADwAAAHZhY3V1bVB1bXBUaW1lQgEB" +
           "IQIALgBEIQIAAAAH/////wEB/////wAAAAAEYMAKAQAAAAQAAABEYXRhAQAEAAAAZGF0YQEBIgIALwEB" +
           "XQAiAgAA/////wQAAAAVYIkKAgAAAAEACwAAAGN1cnJlbnRUZW1wAQEjAgAuAEQjAgAAAAv/////AQH/" +
           "////AAAAABVgiQoCAAAAAQAKAAAAcGF0cm9sVGVtcAEBJAIALgBEJAIAAAAL/////wEB/////wAAAAAV" +
           "YIkKAgAAAAEACwAAAHJ1bm5pbmdUaW1lAQElAgAuAEQlAgAAAAf/////AQH/////AAAAABVgiQoCAAAA" +
           "AQAGAAAAdmFjdXVtAQEmAgAuAEQmAgAAAAf/////AQH/////AAAAAARgwAoBAAAACQAAAEFsYXJtRGF0" +
           "YQEACQAAAGFsYXJtRGF0YQEBJwIALwEBYgAnAgAA/////wMAAAAVYIkKAgAAAAEADQAAAGxlZnRUZW1w" +
           "QWxhcm0BASgCAC4ARCgCAAAAC/////8BAf////8AAAAAFWCJCgIAAAABAA4AAAByaWdodFRlbXBBbGFy" +
           "bQEBKQIALgBEKQIAAAAL/////wEB/////wAAAAAVYIkKAgAAAAEAEAAAAHZhY3V1bUFsYXJtVmFsdWUB" +
           "ASoCAC4ARCoCAAAAC/////8BAf////8AAAAABGDACgEAAAAFAAAAQWxhcm0BAAUAAABhbGFybQEBKwIA" +
           "LwEBZgArAgAA/////wgAAAAVYIkKAgAAAAEACQAAAGRvb3JBbGFybQEBLAIALgBELAIAAAAB/////wEB" +
           "/////wAAAAAVYIkKAgAAAAEAEQAAAGxlZnRNZWNoVGVtcEFsYXJtAQEtAgAuAEQtAgAAAAH/////AQH/" +
           "////AAAAABVgiQoCAAAAAQAUAAAAbGVmdFBsYXRlRGV0ZWN0QWxhcm0BAS4CAC4ARC4CAAAAAf////8B" +
           "Af////8AAAAAFWCJCgIAAAABABIAAAByaWdodE1lY2hUZW1wQWxhcm0BAS8CAC4ARC8CAAAAAf////8B" +
           "Af////8AAAAAFWCJCgIAAAABABUAAAByaWdodFBsYXRlRGV0ZWN0QWxhcm0BATACAC4ARDACAAAAAf//" +
           "//8BAf////8AAAAAFWCJCgIAAAABAAsAAAB2YWN1dW1BbGFybQEBMQIALgBEMQIAAAAB/////wEB////" +
           "/wAAAAAVYIkKAgAAAAEAEgAAAHZhY3V1bUJyZWFrZXJBbGFybQEBMgIALgBEMgIAAAAB/////wEB////" +
           "/wAAAAAVYIkKAgAAAAEAEQAAAHZhY3V1bUdhdWdlMUFsYXJtAQEzAgAuAEQzAgAAAAH/////AQH/////" +
           "AAAAAIRggAoBAAAAAQAKAAAAU2ltdWxhdGlvbgEBNAIALwEBAQA0AgAAAf////8LAAAAFWCJCgIAAAAA" +
           "AAwAAABDdXJyZW50U3RhdGUBATUCAC8BAMgKNQIAAAAV/////wEB/////wIAAAAVYIkKAgAAAAAAAgAA" +
           "AElkAQE2AgAuAEQ2AgAAABH/////AQH/////AAAAABVgiQoCAAAAAAAGAAAATnVtYmVyAQE4AgAuAEQ4" +
           "AgAAAAf/////AQH/////AAAAABVgiQoCAAAAAAAOAAAATGFzdFRyYW5zaXRpb24BAToCAC8BAM8KOgIA" +
           "AAAV/////wEB/////wMAAAAVYIkKAgAAAAAAAgAAAElkAQE7AgAuAEQ7AgAAABH/////AQH/////AAAA" +
           "ABVgiQoCAAAAAAAGAAAATnVtYmVyAQE9AgAuAEQ9AgAAAAf/////AQH/////AAAAABVgiQoCAAAAAAAO" +
           "AAAAVHJhbnNpdGlvblRpbWUBAT4CAC4ARD4CAAABACYB/////wEB/////wAAAAAVYIkKAgAAAAAACQAA" +
           "AERlbGV0YWJsZQEBQgIALgBEQgIAAAAB/////wEB/////wAAAAAVYIkKAgAAAAAACgAAAEF1dG9EZWxl" +
           "dGUBAUMCAC4AREMCAAAAAf////8BAf////8AAAAAFWCJCgIAAAAAAAwAAABSZWN5Y2xlQ291bnQBAUQC" +
           "AC4AREQCAAAABv////8BAf////8AAAAANWCJCgIAAAABAAoAAABVcGRhdGVSYXRlAQFTAgMAAAAAJgAA" +
           "AFRoZSByYXRlIGF0IHdoaWNoIHRoZSBzaW11bGF0aW9uIHJ1bnMuAC4ARFMCAAAAB/////8DA/////8A" +
           "AAAAJGGCCgQAAAABAAUAAABTdGFydAEBVAIDAAAAAEsAAABDYXVzZXMgdGhlIFByb2dyYW0gdG8gdHJh" +
           "bnNpdGlvbiBmcm9tIHRoZSBSZWFkeSBzdGF0ZSB0byB0aGUgUnVubmluZyBzdGF0ZS4ALwEBPgBUAgAA" +
           "AQH/////AAAAACRhggoEAAAAAQAHAAAAU3VzcGVuZAEBVQIDAAAAAE8AAABDYXVzZXMgdGhlIFByb2dy" +
           "YW0gdG8gdHJhbnNpdGlvbiBmcm9tIHRoZSBSdW5uaW5nIHN0YXRlIHRvIHRoZSBTdXNwZW5kZWQgc3Rh" +
           "dGUuAC8BAT8AVQIAAAEB/////wAAAAAkYYIKBAAAAAEABgAAAFJlc3VtZQEBVgIDAAAAAE8AAABDYXVz" +
           "ZXMgdGhlIFByb2dyYW0gdG8gdHJhbnNpdGlvbiBmcm9tIHRoZSBTdXNwZW5kZWQgc3RhdGUgdG8gdGhl" +
           "IFJ1bm5pbmcgc3RhdGUuAC8BAUAAVgIAAAEB/////wAAAAAkYYIKBAAAAAEABAAAAEhhbHQBAVcCAwAA" +
           "AABgAAAAQ2F1c2VzIHRoZSBQcm9ncmFtIHRvIHRyYW5zaXRpb24gZnJvbSB0aGUgUmVhZHksIFJ1bm5p" +
           "bmcgb3IgU3VzcGVuZGVkIHN0YXRlIHRvIHRoZSBIYWx0ZWQgc3RhdGUuAC8BAUEAVwIAAAEB/////wAA" +
           "AAAkYYIKBAAAAAEABQAAAFJlc2V0AQFYAgMAAAAASgAAAENhdXNlcyB0aGUgUHJvZ3JhbSB0byB0cmFu" +
           "c2l0aW9uIGZyb20gdGhlIEhhbHRlZCBzdGF0ZSB0byB0aGUgUmVhZHkgc3RhdGUuAC8BAUIAWAIAAAEB" +
           "/////wAAAAA=";
        #endregion
        #endif
        #endregion

        #region Public Properties
        /// <remarks />
        public CavityState Cavity1
        {
            get
            {
                return m_cavity1;
            }

            set
            {
                if (!Object.ReferenceEquals(m_cavity1, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_cavity1 = value;
            }
        }

        /// <remarks />
        public CavityState Cavity2
        {
            get
            {
                return m_cavity2;
            }

            set
            {
                if (!Object.ReferenceEquals(m_cavity2, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_cavity2 = value;
            }
        }

        /// <remarks />
        public CavityState Cavity3
        {
            get
            {
                return m_cavity3;
            }

            set
            {
                if (!Object.ReferenceEquals(m_cavity3, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_cavity3 = value;
            }
        }

        /// <remarks />
        public CavityState Cavity4
        {
            get
            {
                return m_cavity4;
            }

            set
            {
                if (!Object.ReferenceEquals(m_cavity4, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_cavity4 = value;
            }
        }

        /// <remarks />
        public CavityState Cavity5
        {
            get
            {
                return m_cavity5;
            }

            set
            {
                if (!Object.ReferenceEquals(m_cavity5, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_cavity5 = value;
            }
        }

        /// <remarks />
        public BakingStateMachineState Simulation
        {
            get
            {
                return m_simulation;
            }

            set
            {
                if (!Object.ReferenceEquals(m_simulation, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                m_simulation = value;
            }
        }
        #endregion

        #region Overridden Methods
        /// <remarks />
        public override void GetChildren(
            ISystemContext context,
            IList<BaseInstanceState> children)
        {
            if (m_cavity1 != null)
            {
                children.Add(m_cavity1);
            }

            if (m_cavity2 != null)
            {
                children.Add(m_cavity2);
            }

            if (m_cavity3 != null)
            {
                children.Add(m_cavity3);
            }

            if (m_cavity4 != null)
            {
                children.Add(m_cavity4);
            }

            if (m_cavity5 != null)
            {
                children.Add(m_cavity5);
            }

            if (m_simulation != null)
            {
                children.Add(m_simulation);
            }

            base.GetChildren(context, children);
        }
            
        /// <remarks />
        protected override BaseInstanceState FindChild(
            ISystemContext context,
            QualifiedName browseName,
            bool createOrReplace,
            BaseInstanceState replacement)
        {
            if (QualifiedName.IsNull(browseName))
            {
                return null;
            }

            BaseInstanceState instance = null;

            switch (browseName.Name)
            {
                case Oven.BrowseNames.Cavity1:
                {
                    if (createOrReplace)
                    {
                        if (Cavity1 == null)
                        {
                            if (replacement == null)
                            {
                                Cavity1 = new CavityState(this);
                            }
                            else
                            {
                                Cavity1 = (CavityState)replacement;
                            }
                        }
                    }

                    instance = Cavity1;
                    break;
                }

                case Oven.BrowseNames.Cavity2:
                {
                    if (createOrReplace)
                    {
                        if (Cavity2 == null)
                        {
                            if (replacement == null)
                            {
                                Cavity2 = new CavityState(this);
                            }
                            else
                            {
                                Cavity2 = (CavityState)replacement;
                            }
                        }
                    }

                    instance = Cavity2;
                    break;
                }

                case Oven.BrowseNames.Cavity3:
                {
                    if (createOrReplace)
                    {
                        if (Cavity3 == null)
                        {
                            if (replacement == null)
                            {
                                Cavity3 = new CavityState(this);
                            }
                            else
                            {
                                Cavity3 = (CavityState)replacement;
                            }
                        }
                    }

                    instance = Cavity3;
                    break;
                }

                case Oven.BrowseNames.Cavity4:
                {
                    if (createOrReplace)
                    {
                        if (Cavity4 == null)
                        {
                            if (replacement == null)
                            {
                                Cavity4 = new CavityState(this);
                            }
                            else
                            {
                                Cavity4 = (CavityState)replacement;
                            }
                        }
                    }

                    instance = Cavity4;
                    break;
                }

                case Oven.BrowseNames.Cavity5:
                {
                    if (createOrReplace)
                    {
                        if (Cavity5 == null)
                        {
                            if (replacement == null)
                            {
                                Cavity5 = new CavityState(this);
                            }
                            else
                            {
                                Cavity5 = (CavityState)replacement;
                            }
                        }
                    }

                    instance = Cavity5;
                    break;
                }

                case Oven.BrowseNames.Simulation:
                {
                    if (createOrReplace)
                    {
                        if (Simulation == null)
                        {
                            if (replacement == null)
                            {
                                Simulation = new BakingStateMachineState(this);
                            }
                            else
                            {
                                Simulation = (BakingStateMachineState)replacement;
                            }
                        }
                    }

                    instance = Simulation;
                    break;
                }
            }

            if (instance != null)
            {
                return instance;
            }

            return base.FindChild(context, browseName, createOrReplace, replacement);
        }
        #endregion

        #region Private Fields
        private CavityState m_cavity1;
        private CavityState m_cavity2;
        private CavityState m_cavity3;
        private CavityState m_cavity4;
        private CavityState m_cavity5;
        private BakingStateMachineState m_simulation;
        #endregion
    }
    #endif
    #endregion
}