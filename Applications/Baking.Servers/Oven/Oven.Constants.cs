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
using System.Reflection;
using System.Xml;
using System.Runtime.Serialization;
using Opc.Ua;

namespace Oven
{
    #region Method Identifiers
    /// <remarks />
    /// <exclude />
    [System.CodeDom.Compiler.GeneratedCodeAttribute("Opc.Ua.ModelCompiler", "1.0.0.0")]
    public static partial class Methods
    {
        /// <remarks />
        public const uint BakingStateMachineType_Start = 62;

        /// <remarks />
        public const uint BakingStateMachineType_Suspend = 63;

        /// <remarks />
        public const uint BakingStateMachineType_Resume = 64;

        /// <remarks />
        public const uint BakingStateMachineType_Halt = 65;

        /// <remarks />
        public const uint BakingStateMachineType_Reset = 66;

        /// <remarks />
        public const uint OnloadType_Simulation_Start = 226;

        /// <remarks />
        public const uint OnloadType_Simulation_Suspend = 227;

        /// <remarks />
        public const uint OnloadType_Simulation_Resume = 228;

        /// <remarks />
        public const uint OnloadType_Simulation_Halt = 229;

        /// <remarks />
        public const uint OnloadType_Simulation_Reset = 230;

        /// <remarks />
        public const uint OffloadType_Simulation_Start = 288;

        /// <remarks />
        public const uint OffloadType_Simulation_Suspend = 289;

        /// <remarks />
        public const uint OffloadType_Simulation_Resume = 290;

        /// <remarks />
        public const uint OffloadType_Simulation_Halt = 291;

        /// <remarks />
        public const uint OffloadType_Simulation_Reset = 292;

        /// <remarks />
        public const uint TransferType_Simulation_Start = 338;

        /// <remarks />
        public const uint TransferType_Simulation_Suspend = 339;

        /// <remarks />
        public const uint TransferType_Simulation_Resume = 340;

        /// <remarks />
        public const uint TransferType_Simulation_Halt = 341;

        /// <remarks />
        public const uint TransferType_Simulation_Reset = 342;

        /// <remarks />
        public const uint OvenType_Simulation_Start = 596;

        /// <remarks />
        public const uint OvenType_Simulation_Suspend = 597;

        /// <remarks />
        public const uint OvenType_Simulation_Resume = 598;

        /// <remarks />
        public const uint OvenType_Simulation_Halt = 599;

        /// <remarks />
        public const uint OvenType_Simulation_Reset = 600;
    }
    #endregion

    #region Object Identifiers
    /// <remarks />
    /// <exclude />
    [System.CodeDom.Compiler.GeneratedCodeAttribute("Opc.Ua.ModelCompiler", "1.0.0.0")]
    public static partial class Objects
    {
        /// <remarks />
        public const uint CavityType_State = 112;

        /// <remarks />
        public const uint CavityType_Params = 118;

        /// <remarks />
        public const uint CavityType_Data = 137;

        /// <remarks />
        public const uint CavityType_AlarmData = 142;

        /// <remarks />
        public const uint CavityType_Alarm = 146;

        /// <remarks />
        public const uint OnloadType_State = 175;

        /// <remarks />
        public const uint OnloadType_Alarm = 189;

        /// <remarks />
        public const uint OnloadType_Simulation = 194;

        /// <remarks />
        public const uint OffloadType_State = 244;

        /// <remarks />
        public const uint OffloadType_Alarm = 251;

        /// <remarks />
        public const uint OffloadType_Simulation = 256;

        /// <remarks />
        public const uint TransferType_State = 300;

        /// <remarks />
        public const uint TransferType_Alarm = 303;

        /// <remarks />
        public const uint TransferType_Simulation = 306;

        /// <remarks />
        public const uint OvenType_Cavity1 = 344;

        /// <remarks />
        public const uint OvenType_Cavity1_State = 345;

        /// <remarks />
        public const uint OvenType_Cavity1_Params = 351;

        /// <remarks />
        public const uint OvenType_Cavity1_Data = 370;

        /// <remarks />
        public const uint OvenType_Cavity1_AlarmData = 375;

        /// <remarks />
        public const uint OvenType_Cavity1_Alarm = 379;

        /// <remarks />
        public const uint OvenType_Cavity2 = 388;

        /// <remarks />
        public const uint OvenType_Cavity2_State = 389;

        /// <remarks />
        public const uint OvenType_Cavity2_Params = 395;

        /// <remarks />
        public const uint OvenType_Cavity2_Data = 414;

        /// <remarks />
        public const uint OvenType_Cavity2_AlarmData = 419;

        /// <remarks />
        public const uint OvenType_Cavity2_Alarm = 423;

        /// <remarks />
        public const uint OvenType_Cavity3 = 432;

        /// <remarks />
        public const uint OvenType_Cavity3_State = 433;

        /// <remarks />
        public const uint OvenType_Cavity3_Params = 439;

        /// <remarks />
        public const uint OvenType_Cavity3_Data = 458;

        /// <remarks />
        public const uint OvenType_Cavity3_AlarmData = 463;

        /// <remarks />
        public const uint OvenType_Cavity3_Alarm = 467;

        /// <remarks />
        public const uint OvenType_Cavity4 = 476;

        /// <remarks />
        public const uint OvenType_Cavity4_State = 477;

        /// <remarks />
        public const uint OvenType_Cavity4_Params = 483;

        /// <remarks />
        public const uint OvenType_Cavity4_Data = 502;

        /// <remarks />
        public const uint OvenType_Cavity4_AlarmData = 507;

        /// <remarks />
        public const uint OvenType_Cavity4_Alarm = 511;

        /// <remarks />
        public const uint OvenType_Cavity5 = 520;

        /// <remarks />
        public const uint OvenType_Cavity5_State = 521;

        /// <remarks />
        public const uint OvenType_Cavity5_Params = 527;

        /// <remarks />
        public const uint OvenType_Cavity5_Data = 546;

        /// <remarks />
        public const uint OvenType_Cavity5_AlarmData = 551;

        /// <remarks />
        public const uint OvenType_Cavity5_Alarm = 555;

        /// <remarks />
        public const uint OvenType_Simulation = 564;

        /// <remarks />
        public const uint Baking = 602;
    }
    #endregion

    #region ObjectType Identifiers
    /// <remarks />
    /// <exclude />
    [System.CodeDom.Compiler.GeneratedCodeAttribute("Opc.Ua.ModelCompiler", "1.0.0.0")]
    public static partial class ObjectTypes
    {
        /// <remarks />
        public const uint BakingStateMachineType = 1;

        /// <remarks />
        public const uint CavityStateType = 68;

        /// <remarks />
        public const uint CavityParamType = 74;

        /// <remarks />
        public const uint CavityDataType = 93;

        /// <remarks />
        public const uint CavityAlarmDataType = 98;

        /// <remarks />
        public const uint CavityAlarmType = 102;

        /// <remarks />
        public const uint CavityType = 111;

        /// <remarks />
        public const uint OnloadStateType = 155;

        /// <remarks />
        public const uint OnloadAlarmType = 169;

        /// <remarks />
        public const uint OnloadType = 174;

        /// <remarks />
        public const uint OffloadStateType = 231;

        /// <remarks />
        public const uint OffloadAlarmType = 238;

        /// <remarks />
        public const uint OffloadType = 243;

        /// <remarks />
        public const uint TransferStateType = 293;

        /// <remarks />
        public const uint TransferAlarmType = 296;

        /// <remarks />
        public const uint TransferType = 299;

        /// <remarks />
        public const uint OvenType = 343;
    }
    #endregion

    #region Variable Identifiers
    /// <remarks />
    /// <exclude />
    [System.CodeDom.Compiler.GeneratedCodeAttribute("Opc.Ua.ModelCompiler", "1.0.0.0")]
    public static partial class Variables
    {
        /// <remarks />
        public const uint BakingStateMachineType_CurrentState_Id = 3;

        /// <remarks />
        public const uint BakingStateMachineType_CurrentState_Number = 5;

        /// <remarks />
        public const uint BakingStateMachineType_LastTransition_Id = 8;

        /// <remarks />
        public const uint BakingStateMachineType_LastTransition_Number = 10;

        /// <remarks />
        public const uint BakingStateMachineType_LastTransition_TransitionTime = 11;

        /// <remarks />
        public const uint BakingStateMachineType_ProgramDiagnostic_CreateSessionId = 23;

        /// <remarks />
        public const uint BakingStateMachineType_ProgramDiagnostic_CreateClientName = 24;

        /// <remarks />
        public const uint BakingStateMachineType_ProgramDiagnostic_InvocationCreationTime = 25;

        /// <remarks />
        public const uint BakingStateMachineType_ProgramDiagnostic_LastTransitionTime = 26;

        /// <remarks />
        public const uint BakingStateMachineType_ProgramDiagnostic_LastMethodCall = 27;

        /// <remarks />
        public const uint BakingStateMachineType_ProgramDiagnostic_LastMethodSessionId = 28;

        /// <remarks />
        public const uint BakingStateMachineType_ProgramDiagnostic_LastMethodInputArguments = 29;

        /// <remarks />
        public const uint BakingStateMachineType_ProgramDiagnostic_LastMethodOutputArguments = 30;

        /// <remarks />
        public const uint BakingStateMachineType_ProgramDiagnostic_LastMethodInputValues = 31;

        /// <remarks />
        public const uint BakingStateMachineType_ProgramDiagnostic_LastMethodOutputValues = 32;

        /// <remarks />
        public const uint BakingStateMachineType_ProgramDiagnostic_LastMethodCallTime = 33;

        /// <remarks />
        public const uint BakingStateMachineType_ProgramDiagnostic_LastMethodReturnStatus = 34;

        /// <remarks />
        public const uint BakingStateMachineType_Halted_StateNumber = 37;

        /// <remarks />
        public const uint BakingStateMachineType_Ready_StateNumber = 39;

        /// <remarks />
        public const uint BakingStateMachineType_Running_StateNumber = 41;

        /// <remarks />
        public const uint BakingStateMachineType_Suspended_StateNumber = 43;

        /// <remarks />
        public const uint BakingStateMachineType_HaltedToReady_TransitionNumber = 45;

        /// <remarks />
        public const uint BakingStateMachineType_ReadyToRunning_TransitionNumber = 47;

        /// <remarks />
        public const uint BakingStateMachineType_RunningToHalted_TransitionNumber = 49;

        /// <remarks />
        public const uint BakingStateMachineType_RunningToReady_TransitionNumber = 51;

        /// <remarks />
        public const uint BakingStateMachineType_RunningToSuspended_TransitionNumber = 53;

        /// <remarks />
        public const uint BakingStateMachineType_SuspendedToRunning_TransitionNumber = 55;

        /// <remarks />
        public const uint BakingStateMachineType_SuspendedToHalted_TransitionNumber = 57;

        /// <remarks />
        public const uint BakingStateMachineType_SuspendedToReady_TransitionNumber = 59;

        /// <remarks />
        public const uint BakingStateMachineType_ReadyToHalted_TransitionNumber = 61;

        /// <remarks />
        public const uint BakingStateMachineType_UpdateRate = 67;

        /// <remarks />
        public const uint CavityStateType_doorState = 69;

        /// <remarks />
        public const uint CavityStateType_dwellState = 70;

        /// <remarks />
        public const uint CavityStateType_plateHeaterState = 71;

        /// <remarks />
        public const uint CavityStateType_state = 72;

        /// <remarks />
        public const uint CavityStateType_vacuumBreakerState = 73;

        /// <remarks />
        public const uint CavityParamType_cycleBlowPressure = 75;

        /// <remarks />
        public const uint CavityParamType_cycleBlowTime = 76;

        /// <remarks />
        public const uint CavityParamType_cycleHoldTime = 77;

        /// <remarks />
        public const uint CavityParamType_cycleInterval = 78;

        /// <remarks />
        public const uint CavityParamType_cycleTimes = 79;

        /// <remarks />
        public const uint CavityParamType_maxTemp = 80;

        /// <remarks />
        public const uint CavityParamType_minTemp = 81;

        /// <remarks />
        public const uint CavityParamType_preheatBlowPressure = 82;

        /// <remarks />
        public const uint CavityParamType_preheatPumpTime = 83;

        /// <remarks />
        public const uint CavityParamType_preheatTime = 84;

        /// <remarks />
        public const uint CavityParamType_setTemp = 85;

        /// <remarks />
        public const uint CavityParamType_vacuumA = 86;

        /// <remarks />
        public const uint CavityParamType_vacuumB = 87;

        /// <remarks />
        public const uint CavityParamType_vacuumBreakerPressure = 88;

        /// <remarks />
        public const uint CavityParamType_vacuumBreakerTime = 89;

        /// <remarks />
        public const uint CavityParamType_vacuumHoldTime = 90;

        /// <remarks />
        public const uint CavityParamType_vacuumPumpTimeA = 91;

        /// <remarks />
        public const uint CavityParamType_vacuumPumpTimeB = 92;

        /// <remarks />
        public const uint CavityDataType_currentTemp = 94;

        /// <remarks />
        public const uint CavityDataType_patrolTemp = 95;

        /// <remarks />
        public const uint CavityDataType_runningTime = 96;

        /// <remarks />
        public const uint CavityDataType_vacuum = 97;

        /// <remarks />
        public const uint CavityAlarmDataType_leftTempAlarm = 99;

        /// <remarks />
        public const uint CavityAlarmDataType_rightTempAlarm = 100;

        /// <remarks />
        public const uint CavityAlarmDataType_vacuumAlarmValue = 101;

        /// <remarks />
        public const uint CavityAlarmType_doorAlarm = 103;

        /// <remarks />
        public const uint CavityAlarmType_leftMechTempAlarm = 104;

        /// <remarks />
        public const uint CavityAlarmType_leftPlateDetectAlarm = 105;

        /// <remarks />
        public const uint CavityAlarmType_rightMechTempAlarm = 106;

        /// <remarks />
        public const uint CavityAlarmType_rightPlateDetectAlarm = 107;

        /// <remarks />
        public const uint CavityAlarmType_vacuumAlarm = 108;

        /// <remarks />
        public const uint CavityAlarmType_vacuumBreakerAlarm = 109;

        /// <remarks />
        public const uint CavityAlarmType_vacuumGauge1Alarm = 110;

        /// <remarks />
        public const uint CavityType_State_doorState = 113;

        /// <remarks />
        public const uint CavityType_State_dwellState = 114;

        /// <remarks />
        public const uint CavityType_State_plateHeaterState = 115;

        /// <remarks />
        public const uint CavityType_State_state = 116;

        /// <remarks />
        public const uint CavityType_State_vacuumBreakerState = 117;

        /// <remarks />
        public const uint CavityType_Params_cycleBlowPressure = 119;

        /// <remarks />
        public const uint CavityType_Params_cycleBlowTime = 120;

        /// <remarks />
        public const uint CavityType_Params_cycleHoldTime = 121;

        /// <remarks />
        public const uint CavityType_Params_cycleInterval = 122;

        /// <remarks />
        public const uint CavityType_Params_cycleTimes = 123;

        /// <remarks />
        public const uint CavityType_Params_maxTemp = 124;

        /// <remarks />
        public const uint CavityType_Params_minTemp = 125;

        /// <remarks />
        public const uint CavityType_Params_preheatBlowPressure = 126;

        /// <remarks />
        public const uint CavityType_Params_preheatPumpTime = 127;

        /// <remarks />
        public const uint CavityType_Params_preheatTime = 128;

        /// <remarks />
        public const uint CavityType_Params_setTemp = 129;

        /// <remarks />
        public const uint CavityType_Params_vacuumA = 130;

        /// <remarks />
        public const uint CavityType_Params_vacuumB = 131;

        /// <remarks />
        public const uint CavityType_Params_vacuumBreakerPressure = 132;

        /// <remarks />
        public const uint CavityType_Params_vacuumBreakerTime = 133;

        /// <remarks />
        public const uint CavityType_Params_vacuumHoldTime = 134;

        /// <remarks />
        public const uint CavityType_Params_vacuumPumpTimeA = 135;

        /// <remarks />
        public const uint CavityType_Params_vacuumPumpTimeB = 136;

        /// <remarks />
        public const uint CavityType_Data_currentTemp = 138;

        /// <remarks />
        public const uint CavityType_Data_patrolTemp = 139;

        /// <remarks />
        public const uint CavityType_Data_runningTime = 140;

        /// <remarks />
        public const uint CavityType_Data_vacuum = 141;

        /// <remarks />
        public const uint CavityType_AlarmData_leftTempAlarm = 143;

        /// <remarks />
        public const uint CavityType_AlarmData_rightTempAlarm = 144;

        /// <remarks />
        public const uint CavityType_AlarmData_vacuumAlarmValue = 145;

        /// <remarks />
        public const uint CavityType_Alarm_doorAlarm = 147;

        /// <remarks />
        public const uint CavityType_Alarm_leftMechTempAlarm = 148;

        /// <remarks />
        public const uint CavityType_Alarm_leftPlateDetectAlarm = 149;

        /// <remarks />
        public const uint CavityType_Alarm_rightMechTempAlarm = 150;

        /// <remarks />
        public const uint CavityType_Alarm_rightPlateDetectAlarm = 151;

        /// <remarks />
        public const uint CavityType_Alarm_vacuumAlarm = 152;

        /// <remarks />
        public const uint CavityType_Alarm_vacuumBreakerAlarm = 153;

        /// <remarks />
        public const uint CavityType_Alarm_vacuumGauge1Alarm = 154;

        /// <remarks />
        public const uint OnloadStateType_state = 156;

        /// <remarks />
        public const uint OnloadStateType_plat1PlateState = 157;

        /// <remarks />
        public const uint OnloadStateType_plat2PlateState = 158;

        /// <remarks />
        public const uint OnloadStateType_plat3PlateState = 159;

        /// <remarks />
        public const uint OnloadStateType_plat1PlateBatNum = 160;

        /// <remarks />
        public const uint OnloadStateType_plat2PlateBatNum = 161;

        /// <remarks />
        public const uint OnloadStateType_plat3PlateBatNum = 162;

        /// <remarks />
        public const uint OnloadStateType_robotSafeState = 163;

        /// <remarks />
        public const uint OnloadStateType_bufPlat1State = 164;

        /// <remarks />
        public const uint OnloadStateType_bufPlat2State = 165;

        /// <remarks />
        public const uint OnloadStateType_bufPlat3State = 166;

        /// <remarks />
        public const uint OnloadStateType_bufPlat4State = 167;

        /// <remarks />
        public const uint OnloadStateType_bufPlat5State = 168;

        /// <remarks />
        public const uint OnloadAlarmType_scanner1Alarm = 170;

        /// <remarks />
        public const uint OnloadAlarmType_scanner2Alarm = 171;

        /// <remarks />
        public const uint OnloadAlarmType_plateScannerAlarm = 172;

        /// <remarks />
        public const uint OnloadAlarmType_robotAlarm = 173;

        /// <remarks />
        public const uint OnloadType_State_state = 176;

        /// <remarks />
        public const uint OnloadType_State_plat1PlateState = 177;

        /// <remarks />
        public const uint OnloadType_State_plat2PlateState = 178;

        /// <remarks />
        public const uint OnloadType_State_plat3PlateState = 179;

        /// <remarks />
        public const uint OnloadType_State_plat1PlateBatNum = 180;

        /// <remarks />
        public const uint OnloadType_State_plat2PlateBatNum = 181;

        /// <remarks />
        public const uint OnloadType_State_plat3PlateBatNum = 182;

        /// <remarks />
        public const uint OnloadType_State_robotSafeState = 183;

        /// <remarks />
        public const uint OnloadType_State_bufPlat1State = 184;

        /// <remarks />
        public const uint OnloadType_State_bufPlat2State = 185;

        /// <remarks />
        public const uint OnloadType_State_bufPlat3State = 186;

        /// <remarks />
        public const uint OnloadType_State_bufPlat4State = 187;

        /// <remarks />
        public const uint OnloadType_State_bufPlat5State = 188;

        /// <remarks />
        public const uint OnloadType_Alarm_scanner1Alarm = 190;

        /// <remarks />
        public const uint OnloadType_Alarm_scanner2Alarm = 191;

        /// <remarks />
        public const uint OnloadType_Alarm_plateScannerAlarm = 192;

        /// <remarks />
        public const uint OnloadType_Alarm_robotAlarm = 193;

        /// <remarks />
        public const uint OnloadType_Simulation_CurrentState = 195;

        /// <remarks />
        public const uint OnloadType_Simulation_CurrentState_Id = 196;

        /// <remarks />
        public const uint OnloadType_Simulation_CurrentState_Number = 198;

        /// <remarks />
        public const uint OnloadType_Simulation_LastTransition = 200;

        /// <remarks />
        public const uint OnloadType_Simulation_LastTransition_Id = 201;

        /// <remarks />
        public const uint OnloadType_Simulation_LastTransition_Number = 203;

        /// <remarks />
        public const uint OnloadType_Simulation_LastTransition_TransitionTime = 204;

        /// <remarks />
        public const uint OnloadType_Simulation_Deletable = 208;

        /// <remarks />
        public const uint OnloadType_Simulation_AutoDelete = 209;

        /// <remarks />
        public const uint OnloadType_Simulation_RecycleCount = 210;

        /// <remarks />
        public const uint OnloadType_Simulation_ProgramDiagnostic_CreateSessionId = 212;

        /// <remarks />
        public const uint OnloadType_Simulation_ProgramDiagnostic_CreateClientName = 213;

        /// <remarks />
        public const uint OnloadType_Simulation_ProgramDiagnostic_InvocationCreationTime = 214;

        /// <remarks />
        public const uint OnloadType_Simulation_ProgramDiagnostic_LastTransitionTime = 215;

        /// <remarks />
        public const uint OnloadType_Simulation_ProgramDiagnostic_LastMethodCall = 216;

        /// <remarks />
        public const uint OnloadType_Simulation_ProgramDiagnostic_LastMethodSessionId = 217;

        /// <remarks />
        public const uint OnloadType_Simulation_ProgramDiagnostic_LastMethodInputArguments = 218;

        /// <remarks />
        public const uint OnloadType_Simulation_ProgramDiagnostic_LastMethodOutputArguments = 219;

        /// <remarks />
        public const uint OnloadType_Simulation_ProgramDiagnostic_LastMethodInputValues = 220;

        /// <remarks />
        public const uint OnloadType_Simulation_ProgramDiagnostic_LastMethodOutputValues = 221;

        /// <remarks />
        public const uint OnloadType_Simulation_ProgramDiagnostic_LastMethodCallTime = 222;

        /// <remarks />
        public const uint OnloadType_Simulation_ProgramDiagnostic_LastMethodReturnStatus = 223;

        /// <remarks />
        public const uint OnloadType_Simulation_UpdateRate = 225;

        /// <remarks />
        public const uint OffloadStateType_state = 232;

        /// <remarks />
        public const uint OffloadStateType_plat1PlateState = 233;

        /// <remarks />
        public const uint OffloadStateType_plat2PlateState = 234;

        /// <remarks />
        public const uint OffloadStateType_plat1PlateBatNum = 235;

        /// <remarks />
        public const uint OffloadStateType_plat2PlateBatNum = 236;

        /// <remarks />
        public const uint OffloadStateType_robotSafeState = 237;

        /// <remarks />
        public const uint OffloadAlarmType_fingerAlarm = 239;

        /// <remarks />
        public const uint OffloadAlarmType_fingerCommAlarm = 240;

        /// <remarks />
        public const uint OffloadAlarmType_plat1Alarm = 241;

        /// <remarks />
        public const uint OffloadAlarmType_plat2Alarm = 242;

        /// <remarks />
        public const uint OffloadType_State_state = 245;

        /// <remarks />
        public const uint OffloadType_State_plat1PlateState = 246;

        /// <remarks />
        public const uint OffloadType_State_plat2PlateState = 247;

        /// <remarks />
        public const uint OffloadType_State_plat1PlateBatNum = 248;

        /// <remarks />
        public const uint OffloadType_State_plat2PlateBatNum = 249;

        /// <remarks />
        public const uint OffloadType_State_robotSafeState = 250;

        /// <remarks />
        public const uint OffloadType_Alarm_fingerAlarm = 252;

        /// <remarks />
        public const uint OffloadType_Alarm_fingerCommAlarm = 253;

        /// <remarks />
        public const uint OffloadType_Alarm_plat1Alarm = 254;

        /// <remarks />
        public const uint OffloadType_Alarm_plat2Alarm = 255;

        /// <remarks />
        public const uint OffloadType_Simulation_CurrentState = 257;

        /// <remarks />
        public const uint OffloadType_Simulation_CurrentState_Id = 258;

        /// <remarks />
        public const uint OffloadType_Simulation_CurrentState_Number = 260;

        /// <remarks />
        public const uint OffloadType_Simulation_LastTransition = 262;

        /// <remarks />
        public const uint OffloadType_Simulation_LastTransition_Id = 263;

        /// <remarks />
        public const uint OffloadType_Simulation_LastTransition_Number = 265;

        /// <remarks />
        public const uint OffloadType_Simulation_LastTransition_TransitionTime = 266;

        /// <remarks />
        public const uint OffloadType_Simulation_Deletable = 270;

        /// <remarks />
        public const uint OffloadType_Simulation_AutoDelete = 271;

        /// <remarks />
        public const uint OffloadType_Simulation_RecycleCount = 272;

        /// <remarks />
        public const uint OffloadType_Simulation_ProgramDiagnostic_CreateSessionId = 274;

        /// <remarks />
        public const uint OffloadType_Simulation_ProgramDiagnostic_CreateClientName = 275;

        /// <remarks />
        public const uint OffloadType_Simulation_ProgramDiagnostic_InvocationCreationTime = 276;

        /// <remarks />
        public const uint OffloadType_Simulation_ProgramDiagnostic_LastTransitionTime = 277;

        /// <remarks />
        public const uint OffloadType_Simulation_ProgramDiagnostic_LastMethodCall = 278;

        /// <remarks />
        public const uint OffloadType_Simulation_ProgramDiagnostic_LastMethodSessionId = 279;

        /// <remarks />
        public const uint OffloadType_Simulation_ProgramDiagnostic_LastMethodInputArguments = 280;

        /// <remarks />
        public const uint OffloadType_Simulation_ProgramDiagnostic_LastMethodOutputArguments = 281;

        /// <remarks />
        public const uint OffloadType_Simulation_ProgramDiagnostic_LastMethodInputValues = 282;

        /// <remarks />
        public const uint OffloadType_Simulation_ProgramDiagnostic_LastMethodOutputValues = 283;

        /// <remarks />
        public const uint OffloadType_Simulation_ProgramDiagnostic_LastMethodCallTime = 284;

        /// <remarks />
        public const uint OffloadType_Simulation_ProgramDiagnostic_LastMethodReturnStatus = 285;

        /// <remarks />
        public const uint OffloadType_Simulation_UpdateRate = 287;

        /// <remarks />
        public const uint TransferStateType_state = 294;

        /// <remarks />
        public const uint TransferStateType_robotSafeState = 295;

        /// <remarks />
        public const uint TransferAlarmType_robotCommAlarm = 297;

        /// <remarks />
        public const uint TransferAlarmType_robotAlarm = 298;

        /// <remarks />
        public const uint TransferType_State_state = 301;

        /// <remarks />
        public const uint TransferType_State_robotSafeState = 302;

        /// <remarks />
        public const uint TransferType_Alarm_robotCommAlarm = 304;

        /// <remarks />
        public const uint TransferType_Alarm_robotAlarm = 305;

        /// <remarks />
        public const uint TransferType_Simulation_CurrentState = 307;

        /// <remarks />
        public const uint TransferType_Simulation_CurrentState_Id = 308;

        /// <remarks />
        public const uint TransferType_Simulation_CurrentState_Number = 310;

        /// <remarks />
        public const uint TransferType_Simulation_LastTransition = 312;

        /// <remarks />
        public const uint TransferType_Simulation_LastTransition_Id = 313;

        /// <remarks />
        public const uint TransferType_Simulation_LastTransition_Number = 315;

        /// <remarks />
        public const uint TransferType_Simulation_LastTransition_TransitionTime = 316;

        /// <remarks />
        public const uint TransferType_Simulation_Deletable = 320;

        /// <remarks />
        public const uint TransferType_Simulation_AutoDelete = 321;

        /// <remarks />
        public const uint TransferType_Simulation_RecycleCount = 322;

        /// <remarks />
        public const uint TransferType_Simulation_ProgramDiagnostic_CreateSessionId = 324;

        /// <remarks />
        public const uint TransferType_Simulation_ProgramDiagnostic_CreateClientName = 325;

        /// <remarks />
        public const uint TransferType_Simulation_ProgramDiagnostic_InvocationCreationTime = 326;

        /// <remarks />
        public const uint TransferType_Simulation_ProgramDiagnostic_LastTransitionTime = 327;

        /// <remarks />
        public const uint TransferType_Simulation_ProgramDiagnostic_LastMethodCall = 328;

        /// <remarks />
        public const uint TransferType_Simulation_ProgramDiagnostic_LastMethodSessionId = 329;

        /// <remarks />
        public const uint TransferType_Simulation_ProgramDiagnostic_LastMethodInputArguments = 330;

        /// <remarks />
        public const uint TransferType_Simulation_ProgramDiagnostic_LastMethodOutputArguments = 331;

        /// <remarks />
        public const uint TransferType_Simulation_ProgramDiagnostic_LastMethodInputValues = 332;

        /// <remarks />
        public const uint TransferType_Simulation_ProgramDiagnostic_LastMethodOutputValues = 333;

        /// <remarks />
        public const uint TransferType_Simulation_ProgramDiagnostic_LastMethodCallTime = 334;

        /// <remarks />
        public const uint TransferType_Simulation_ProgramDiagnostic_LastMethodReturnStatus = 335;

        /// <remarks />
        public const uint TransferType_Simulation_UpdateRate = 337;

        /// <remarks />
        public const uint OvenType_Cavity1_State_doorState = 346;

        /// <remarks />
        public const uint OvenType_Cavity1_State_dwellState = 347;

        /// <remarks />
        public const uint OvenType_Cavity1_State_plateHeaterState = 348;

        /// <remarks />
        public const uint OvenType_Cavity1_State_state = 349;

        /// <remarks />
        public const uint OvenType_Cavity1_State_vacuumBreakerState = 350;

        /// <remarks />
        public const uint OvenType_Cavity1_Params_cycleBlowPressure = 352;

        /// <remarks />
        public const uint OvenType_Cavity1_Params_cycleBlowTime = 353;

        /// <remarks />
        public const uint OvenType_Cavity1_Params_cycleHoldTime = 354;

        /// <remarks />
        public const uint OvenType_Cavity1_Params_cycleInterval = 355;

        /// <remarks />
        public const uint OvenType_Cavity1_Params_cycleTimes = 356;

        /// <remarks />
        public const uint OvenType_Cavity1_Params_maxTemp = 357;

        /// <remarks />
        public const uint OvenType_Cavity1_Params_minTemp = 358;

        /// <remarks />
        public const uint OvenType_Cavity1_Params_preheatBlowPressure = 359;

        /// <remarks />
        public const uint OvenType_Cavity1_Params_preheatPumpTime = 360;

        /// <remarks />
        public const uint OvenType_Cavity1_Params_preheatTime = 361;

        /// <remarks />
        public const uint OvenType_Cavity1_Params_setTemp = 362;

        /// <remarks />
        public const uint OvenType_Cavity1_Params_vacuumA = 363;

        /// <remarks />
        public const uint OvenType_Cavity1_Params_vacuumB = 364;

        /// <remarks />
        public const uint OvenType_Cavity1_Params_vacuumBreakerPressure = 365;

        /// <remarks />
        public const uint OvenType_Cavity1_Params_vacuumBreakerTime = 366;

        /// <remarks />
        public const uint OvenType_Cavity1_Params_vacuumHoldTime = 367;

        /// <remarks />
        public const uint OvenType_Cavity1_Params_vacuumPumpTimeA = 368;

        /// <remarks />
        public const uint OvenType_Cavity1_Params_vacuumPumpTimeB = 369;

        /// <remarks />
        public const uint OvenType_Cavity1_Data_currentTemp = 371;

        /// <remarks />
        public const uint OvenType_Cavity1_Data_patrolTemp = 372;

        /// <remarks />
        public const uint OvenType_Cavity1_Data_runningTime = 373;

        /// <remarks />
        public const uint OvenType_Cavity1_Data_vacuum = 374;

        /// <remarks />
        public const uint OvenType_Cavity1_AlarmData_leftTempAlarm = 376;

        /// <remarks />
        public const uint OvenType_Cavity1_AlarmData_rightTempAlarm = 377;

        /// <remarks />
        public const uint OvenType_Cavity1_AlarmData_vacuumAlarmValue = 378;

        /// <remarks />
        public const uint OvenType_Cavity1_Alarm_doorAlarm = 380;

        /// <remarks />
        public const uint OvenType_Cavity1_Alarm_leftMechTempAlarm = 381;

        /// <remarks />
        public const uint OvenType_Cavity1_Alarm_leftPlateDetectAlarm = 382;

        /// <remarks />
        public const uint OvenType_Cavity1_Alarm_rightMechTempAlarm = 383;

        /// <remarks />
        public const uint OvenType_Cavity1_Alarm_rightPlateDetectAlarm = 384;

        /// <remarks />
        public const uint OvenType_Cavity1_Alarm_vacuumAlarm = 385;

        /// <remarks />
        public const uint OvenType_Cavity1_Alarm_vacuumBreakerAlarm = 386;

        /// <remarks />
        public const uint OvenType_Cavity1_Alarm_vacuumGauge1Alarm = 387;

        /// <remarks />
        public const uint OvenType_Cavity2_State_doorState = 390;

        /// <remarks />
        public const uint OvenType_Cavity2_State_dwellState = 391;

        /// <remarks />
        public const uint OvenType_Cavity2_State_plateHeaterState = 392;

        /// <remarks />
        public const uint OvenType_Cavity2_State_state = 393;

        /// <remarks />
        public const uint OvenType_Cavity2_State_vacuumBreakerState = 394;

        /// <remarks />
        public const uint OvenType_Cavity2_Params_cycleBlowPressure = 396;

        /// <remarks />
        public const uint OvenType_Cavity2_Params_cycleBlowTime = 397;

        /// <remarks />
        public const uint OvenType_Cavity2_Params_cycleHoldTime = 398;

        /// <remarks />
        public const uint OvenType_Cavity2_Params_cycleInterval = 399;

        /// <remarks />
        public const uint OvenType_Cavity2_Params_cycleTimes = 400;

        /// <remarks />
        public const uint OvenType_Cavity2_Params_maxTemp = 401;

        /// <remarks />
        public const uint OvenType_Cavity2_Params_minTemp = 402;

        /// <remarks />
        public const uint OvenType_Cavity2_Params_preheatBlowPressure = 403;

        /// <remarks />
        public const uint OvenType_Cavity2_Params_preheatPumpTime = 404;

        /// <remarks />
        public const uint OvenType_Cavity2_Params_preheatTime = 405;

        /// <remarks />
        public const uint OvenType_Cavity2_Params_setTemp = 406;

        /// <remarks />
        public const uint OvenType_Cavity2_Params_vacuumA = 407;

        /// <remarks />
        public const uint OvenType_Cavity2_Params_vacuumB = 408;

        /// <remarks />
        public const uint OvenType_Cavity2_Params_vacuumBreakerPressure = 409;

        /// <remarks />
        public const uint OvenType_Cavity2_Params_vacuumBreakerTime = 410;

        /// <remarks />
        public const uint OvenType_Cavity2_Params_vacuumHoldTime = 411;

        /// <remarks />
        public const uint OvenType_Cavity2_Params_vacuumPumpTimeA = 412;

        /// <remarks />
        public const uint OvenType_Cavity2_Params_vacuumPumpTimeB = 413;

        /// <remarks />
        public const uint OvenType_Cavity2_Data_currentTemp = 415;

        /// <remarks />
        public const uint OvenType_Cavity2_Data_patrolTemp = 416;

        /// <remarks />
        public const uint OvenType_Cavity2_Data_runningTime = 417;

        /// <remarks />
        public const uint OvenType_Cavity2_Data_vacuum = 418;

        /// <remarks />
        public const uint OvenType_Cavity2_AlarmData_leftTempAlarm = 420;

        /// <remarks />
        public const uint OvenType_Cavity2_AlarmData_rightTempAlarm = 421;

        /// <remarks />
        public const uint OvenType_Cavity2_AlarmData_vacuumAlarmValue = 422;

        /// <remarks />
        public const uint OvenType_Cavity2_Alarm_doorAlarm = 424;

        /// <remarks />
        public const uint OvenType_Cavity2_Alarm_leftMechTempAlarm = 425;

        /// <remarks />
        public const uint OvenType_Cavity2_Alarm_leftPlateDetectAlarm = 426;

        /// <remarks />
        public const uint OvenType_Cavity2_Alarm_rightMechTempAlarm = 427;

        /// <remarks />
        public const uint OvenType_Cavity2_Alarm_rightPlateDetectAlarm = 428;

        /// <remarks />
        public const uint OvenType_Cavity2_Alarm_vacuumAlarm = 429;

        /// <remarks />
        public const uint OvenType_Cavity2_Alarm_vacuumBreakerAlarm = 430;

        /// <remarks />
        public const uint OvenType_Cavity2_Alarm_vacuumGauge1Alarm = 431;

        /// <remarks />
        public const uint OvenType_Cavity3_State_doorState = 434;

        /// <remarks />
        public const uint OvenType_Cavity3_State_dwellState = 435;

        /// <remarks />
        public const uint OvenType_Cavity3_State_plateHeaterState = 436;

        /// <remarks />
        public const uint OvenType_Cavity3_State_state = 437;

        /// <remarks />
        public const uint OvenType_Cavity3_State_vacuumBreakerState = 438;

        /// <remarks />
        public const uint OvenType_Cavity3_Params_cycleBlowPressure = 440;

        /// <remarks />
        public const uint OvenType_Cavity3_Params_cycleBlowTime = 441;

        /// <remarks />
        public const uint OvenType_Cavity3_Params_cycleHoldTime = 442;

        /// <remarks />
        public const uint OvenType_Cavity3_Params_cycleInterval = 443;

        /// <remarks />
        public const uint OvenType_Cavity3_Params_cycleTimes = 444;

        /// <remarks />
        public const uint OvenType_Cavity3_Params_maxTemp = 445;

        /// <remarks />
        public const uint OvenType_Cavity3_Params_minTemp = 446;

        /// <remarks />
        public const uint OvenType_Cavity3_Params_preheatBlowPressure = 447;

        /// <remarks />
        public const uint OvenType_Cavity3_Params_preheatPumpTime = 448;

        /// <remarks />
        public const uint OvenType_Cavity3_Params_preheatTime = 449;

        /// <remarks />
        public const uint OvenType_Cavity3_Params_setTemp = 450;

        /// <remarks />
        public const uint OvenType_Cavity3_Params_vacuumA = 451;

        /// <remarks />
        public const uint OvenType_Cavity3_Params_vacuumB = 452;

        /// <remarks />
        public const uint OvenType_Cavity3_Params_vacuumBreakerPressure = 453;

        /// <remarks />
        public const uint OvenType_Cavity3_Params_vacuumBreakerTime = 454;

        /// <remarks />
        public const uint OvenType_Cavity3_Params_vacuumHoldTime = 455;

        /// <remarks />
        public const uint OvenType_Cavity3_Params_vacuumPumpTimeA = 456;

        /// <remarks />
        public const uint OvenType_Cavity3_Params_vacuumPumpTimeB = 457;

        /// <remarks />
        public const uint OvenType_Cavity3_Data_currentTemp = 459;

        /// <remarks />
        public const uint OvenType_Cavity3_Data_patrolTemp = 460;

        /// <remarks />
        public const uint OvenType_Cavity3_Data_runningTime = 461;

        /// <remarks />
        public const uint OvenType_Cavity3_Data_vacuum = 462;

        /// <remarks />
        public const uint OvenType_Cavity3_AlarmData_leftTempAlarm = 464;

        /// <remarks />
        public const uint OvenType_Cavity3_AlarmData_rightTempAlarm = 465;

        /// <remarks />
        public const uint OvenType_Cavity3_AlarmData_vacuumAlarmValue = 466;

        /// <remarks />
        public const uint OvenType_Cavity3_Alarm_doorAlarm = 468;

        /// <remarks />
        public const uint OvenType_Cavity3_Alarm_leftMechTempAlarm = 469;

        /// <remarks />
        public const uint OvenType_Cavity3_Alarm_leftPlateDetectAlarm = 470;

        /// <remarks />
        public const uint OvenType_Cavity3_Alarm_rightMechTempAlarm = 471;

        /// <remarks />
        public const uint OvenType_Cavity3_Alarm_rightPlateDetectAlarm = 472;

        /// <remarks />
        public const uint OvenType_Cavity3_Alarm_vacuumAlarm = 473;

        /// <remarks />
        public const uint OvenType_Cavity3_Alarm_vacuumBreakerAlarm = 474;

        /// <remarks />
        public const uint OvenType_Cavity3_Alarm_vacuumGauge1Alarm = 475;

        /// <remarks />
        public const uint OvenType_Cavity4_State_doorState = 478;

        /// <remarks />
        public const uint OvenType_Cavity4_State_dwellState = 479;

        /// <remarks />
        public const uint OvenType_Cavity4_State_plateHeaterState = 480;

        /// <remarks />
        public const uint OvenType_Cavity4_State_state = 481;

        /// <remarks />
        public const uint OvenType_Cavity4_State_vacuumBreakerState = 482;

        /// <remarks />
        public const uint OvenType_Cavity4_Params_cycleBlowPressure = 484;

        /// <remarks />
        public const uint OvenType_Cavity4_Params_cycleBlowTime = 485;

        /// <remarks />
        public const uint OvenType_Cavity4_Params_cycleHoldTime = 486;

        /// <remarks />
        public const uint OvenType_Cavity4_Params_cycleInterval = 487;

        /// <remarks />
        public const uint OvenType_Cavity4_Params_cycleTimes = 488;

        /// <remarks />
        public const uint OvenType_Cavity4_Params_maxTemp = 489;

        /// <remarks />
        public const uint OvenType_Cavity4_Params_minTemp = 490;

        /// <remarks />
        public const uint OvenType_Cavity4_Params_preheatBlowPressure = 491;

        /// <remarks />
        public const uint OvenType_Cavity4_Params_preheatPumpTime = 492;

        /// <remarks />
        public const uint OvenType_Cavity4_Params_preheatTime = 493;

        /// <remarks />
        public const uint OvenType_Cavity4_Params_setTemp = 494;

        /// <remarks />
        public const uint OvenType_Cavity4_Params_vacuumA = 495;

        /// <remarks />
        public const uint OvenType_Cavity4_Params_vacuumB = 496;

        /// <remarks />
        public const uint OvenType_Cavity4_Params_vacuumBreakerPressure = 497;

        /// <remarks />
        public const uint OvenType_Cavity4_Params_vacuumBreakerTime = 498;

        /// <remarks />
        public const uint OvenType_Cavity4_Params_vacuumHoldTime = 499;

        /// <remarks />
        public const uint OvenType_Cavity4_Params_vacuumPumpTimeA = 500;

        /// <remarks />
        public const uint OvenType_Cavity4_Params_vacuumPumpTimeB = 501;

        /// <remarks />
        public const uint OvenType_Cavity4_Data_currentTemp = 503;

        /// <remarks />
        public const uint OvenType_Cavity4_Data_patrolTemp = 504;

        /// <remarks />
        public const uint OvenType_Cavity4_Data_runningTime = 505;

        /// <remarks />
        public const uint OvenType_Cavity4_Data_vacuum = 506;

        /// <remarks />
        public const uint OvenType_Cavity4_AlarmData_leftTempAlarm = 508;

        /// <remarks />
        public const uint OvenType_Cavity4_AlarmData_rightTempAlarm = 509;

        /// <remarks />
        public const uint OvenType_Cavity4_AlarmData_vacuumAlarmValue = 510;

        /// <remarks />
        public const uint OvenType_Cavity4_Alarm_doorAlarm = 512;

        /// <remarks />
        public const uint OvenType_Cavity4_Alarm_leftMechTempAlarm = 513;

        /// <remarks />
        public const uint OvenType_Cavity4_Alarm_leftPlateDetectAlarm = 514;

        /// <remarks />
        public const uint OvenType_Cavity4_Alarm_rightMechTempAlarm = 515;

        /// <remarks />
        public const uint OvenType_Cavity4_Alarm_rightPlateDetectAlarm = 516;

        /// <remarks />
        public const uint OvenType_Cavity4_Alarm_vacuumAlarm = 517;

        /// <remarks />
        public const uint OvenType_Cavity4_Alarm_vacuumBreakerAlarm = 518;

        /// <remarks />
        public const uint OvenType_Cavity4_Alarm_vacuumGauge1Alarm = 519;

        /// <remarks />
        public const uint OvenType_Cavity5_State_doorState = 522;

        /// <remarks />
        public const uint OvenType_Cavity5_State_dwellState = 523;

        /// <remarks />
        public const uint OvenType_Cavity5_State_plateHeaterState = 524;

        /// <remarks />
        public const uint OvenType_Cavity5_State_state = 525;

        /// <remarks />
        public const uint OvenType_Cavity5_State_vacuumBreakerState = 526;

        /// <remarks />
        public const uint OvenType_Cavity5_Params_cycleBlowPressure = 528;

        /// <remarks />
        public const uint OvenType_Cavity5_Params_cycleBlowTime = 529;

        /// <remarks />
        public const uint OvenType_Cavity5_Params_cycleHoldTime = 530;

        /// <remarks />
        public const uint OvenType_Cavity5_Params_cycleInterval = 531;

        /// <remarks />
        public const uint OvenType_Cavity5_Params_cycleTimes = 532;

        /// <remarks />
        public const uint OvenType_Cavity5_Params_maxTemp = 533;

        /// <remarks />
        public const uint OvenType_Cavity5_Params_minTemp = 534;

        /// <remarks />
        public const uint OvenType_Cavity5_Params_preheatBlowPressure = 535;

        /// <remarks />
        public const uint OvenType_Cavity5_Params_preheatPumpTime = 536;

        /// <remarks />
        public const uint OvenType_Cavity5_Params_preheatTime = 537;

        /// <remarks />
        public const uint OvenType_Cavity5_Params_setTemp = 538;

        /// <remarks />
        public const uint OvenType_Cavity5_Params_vacuumA = 539;

        /// <remarks />
        public const uint OvenType_Cavity5_Params_vacuumB = 540;

        /// <remarks />
        public const uint OvenType_Cavity5_Params_vacuumBreakerPressure = 541;

        /// <remarks />
        public const uint OvenType_Cavity5_Params_vacuumBreakerTime = 542;

        /// <remarks />
        public const uint OvenType_Cavity5_Params_vacuumHoldTime = 543;

        /// <remarks />
        public const uint OvenType_Cavity5_Params_vacuumPumpTimeA = 544;

        /// <remarks />
        public const uint OvenType_Cavity5_Params_vacuumPumpTimeB = 545;

        /// <remarks />
        public const uint OvenType_Cavity5_Data_currentTemp = 547;

        /// <remarks />
        public const uint OvenType_Cavity5_Data_patrolTemp = 548;

        /// <remarks />
        public const uint OvenType_Cavity5_Data_runningTime = 549;

        /// <remarks />
        public const uint OvenType_Cavity5_Data_vacuum = 550;

        /// <remarks />
        public const uint OvenType_Cavity5_AlarmData_leftTempAlarm = 552;

        /// <remarks />
        public const uint OvenType_Cavity5_AlarmData_rightTempAlarm = 553;

        /// <remarks />
        public const uint OvenType_Cavity5_AlarmData_vacuumAlarmValue = 554;

        /// <remarks />
        public const uint OvenType_Cavity5_Alarm_doorAlarm = 556;

        /// <remarks />
        public const uint OvenType_Cavity5_Alarm_leftMechTempAlarm = 557;

        /// <remarks />
        public const uint OvenType_Cavity5_Alarm_leftPlateDetectAlarm = 558;

        /// <remarks />
        public const uint OvenType_Cavity5_Alarm_rightMechTempAlarm = 559;

        /// <remarks />
        public const uint OvenType_Cavity5_Alarm_rightPlateDetectAlarm = 560;

        /// <remarks />
        public const uint OvenType_Cavity5_Alarm_vacuumAlarm = 561;

        /// <remarks />
        public const uint OvenType_Cavity5_Alarm_vacuumBreakerAlarm = 562;

        /// <remarks />
        public const uint OvenType_Cavity5_Alarm_vacuumGauge1Alarm = 563;

        /// <remarks />
        public const uint OvenType_Simulation_CurrentState = 565;

        /// <remarks />
        public const uint OvenType_Simulation_CurrentState_Id = 566;

        /// <remarks />
        public const uint OvenType_Simulation_CurrentState_Number = 568;

        /// <remarks />
        public const uint OvenType_Simulation_LastTransition = 570;

        /// <remarks />
        public const uint OvenType_Simulation_LastTransition_Id = 571;

        /// <remarks />
        public const uint OvenType_Simulation_LastTransition_Number = 573;

        /// <remarks />
        public const uint OvenType_Simulation_LastTransition_TransitionTime = 574;

        /// <remarks />
        public const uint OvenType_Simulation_Deletable = 578;

        /// <remarks />
        public const uint OvenType_Simulation_AutoDelete = 579;

        /// <remarks />
        public const uint OvenType_Simulation_RecycleCount = 580;

        /// <remarks />
        public const uint OvenType_Simulation_ProgramDiagnostic_CreateSessionId = 582;

        /// <remarks />
        public const uint OvenType_Simulation_ProgramDiagnostic_CreateClientName = 583;

        /// <remarks />
        public const uint OvenType_Simulation_ProgramDiagnostic_InvocationCreationTime = 584;

        /// <remarks />
        public const uint OvenType_Simulation_ProgramDiagnostic_LastTransitionTime = 585;

        /// <remarks />
        public const uint OvenType_Simulation_ProgramDiagnostic_LastMethodCall = 586;

        /// <remarks />
        public const uint OvenType_Simulation_ProgramDiagnostic_LastMethodSessionId = 587;

        /// <remarks />
        public const uint OvenType_Simulation_ProgramDiagnostic_LastMethodInputArguments = 588;

        /// <remarks />
        public const uint OvenType_Simulation_ProgramDiagnostic_LastMethodOutputArguments = 589;

        /// <remarks />
        public const uint OvenType_Simulation_ProgramDiagnostic_LastMethodInputValues = 590;

        /// <remarks />
        public const uint OvenType_Simulation_ProgramDiagnostic_LastMethodOutputValues = 591;

        /// <remarks />
        public const uint OvenType_Simulation_ProgramDiagnostic_LastMethodCallTime = 592;

        /// <remarks />
        public const uint OvenType_Simulation_ProgramDiagnostic_LastMethodReturnStatus = 593;

        /// <remarks />
        public const uint OvenType_Simulation_UpdateRate = 595;
    }
    #endregion

    #region Method Node Identifiers
    /// <remarks />
    /// <exclude />
    [System.CodeDom.Compiler.GeneratedCodeAttribute("Opc.Ua.ModelCompiler", "1.0.0.0")]
    public static partial class MethodIds
    {
        /// <remarks />
        public static readonly ExpandedNodeId BakingStateMachineType_Start = new ExpandedNodeId(Oven.Methods.BakingStateMachineType_Start, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId BakingStateMachineType_Suspend = new ExpandedNodeId(Oven.Methods.BakingStateMachineType_Suspend, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId BakingStateMachineType_Resume = new ExpandedNodeId(Oven.Methods.BakingStateMachineType_Resume, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId BakingStateMachineType_Halt = new ExpandedNodeId(Oven.Methods.BakingStateMachineType_Halt, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId BakingStateMachineType_Reset = new ExpandedNodeId(Oven.Methods.BakingStateMachineType_Reset, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadType_Simulation_Start = new ExpandedNodeId(Oven.Methods.OnloadType_Simulation_Start, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadType_Simulation_Suspend = new ExpandedNodeId(Oven.Methods.OnloadType_Simulation_Suspend, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadType_Simulation_Resume = new ExpandedNodeId(Oven.Methods.OnloadType_Simulation_Resume, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadType_Simulation_Halt = new ExpandedNodeId(Oven.Methods.OnloadType_Simulation_Halt, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadType_Simulation_Reset = new ExpandedNodeId(Oven.Methods.OnloadType_Simulation_Reset, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OffloadType_Simulation_Start = new ExpandedNodeId(Oven.Methods.OffloadType_Simulation_Start, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OffloadType_Simulation_Suspend = new ExpandedNodeId(Oven.Methods.OffloadType_Simulation_Suspend, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OffloadType_Simulation_Resume = new ExpandedNodeId(Oven.Methods.OffloadType_Simulation_Resume, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OffloadType_Simulation_Halt = new ExpandedNodeId(Oven.Methods.OffloadType_Simulation_Halt, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OffloadType_Simulation_Reset = new ExpandedNodeId(Oven.Methods.OffloadType_Simulation_Reset, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId TransferType_Simulation_Start = new ExpandedNodeId(Oven.Methods.TransferType_Simulation_Start, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId TransferType_Simulation_Suspend = new ExpandedNodeId(Oven.Methods.TransferType_Simulation_Suspend, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId TransferType_Simulation_Resume = new ExpandedNodeId(Oven.Methods.TransferType_Simulation_Resume, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId TransferType_Simulation_Halt = new ExpandedNodeId(Oven.Methods.TransferType_Simulation_Halt, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId TransferType_Simulation_Reset = new ExpandedNodeId(Oven.Methods.TransferType_Simulation_Reset, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Simulation_Start = new ExpandedNodeId(Oven.Methods.OvenType_Simulation_Start, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Simulation_Suspend = new ExpandedNodeId(Oven.Methods.OvenType_Simulation_Suspend, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Simulation_Resume = new ExpandedNodeId(Oven.Methods.OvenType_Simulation_Resume, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Simulation_Halt = new ExpandedNodeId(Oven.Methods.OvenType_Simulation_Halt, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Simulation_Reset = new ExpandedNodeId(Oven.Methods.OvenType_Simulation_Reset, Oven.Namespaces.Oven);
    }
    #endregion

    #region Object Node Identifiers
    /// <remarks />
    /// <exclude />
    [System.CodeDom.Compiler.GeneratedCodeAttribute("Opc.Ua.ModelCompiler", "1.0.0.0")]
    public static partial class ObjectIds
    {
        /// <remarks />
        public static readonly ExpandedNodeId CavityType_State = new ExpandedNodeId(Oven.Objects.CavityType_State, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityType_Params = new ExpandedNodeId(Oven.Objects.CavityType_Params, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityType_Data = new ExpandedNodeId(Oven.Objects.CavityType_Data, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityType_AlarmData = new ExpandedNodeId(Oven.Objects.CavityType_AlarmData, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityType_Alarm = new ExpandedNodeId(Oven.Objects.CavityType_Alarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadType_State = new ExpandedNodeId(Oven.Objects.OnloadType_State, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadType_Alarm = new ExpandedNodeId(Oven.Objects.OnloadType_Alarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadType_Simulation = new ExpandedNodeId(Oven.Objects.OnloadType_Simulation, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OffloadType_State = new ExpandedNodeId(Oven.Objects.OffloadType_State, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OffloadType_Alarm = new ExpandedNodeId(Oven.Objects.OffloadType_Alarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OffloadType_Simulation = new ExpandedNodeId(Oven.Objects.OffloadType_Simulation, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId TransferType_State = new ExpandedNodeId(Oven.Objects.TransferType_State, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId TransferType_Alarm = new ExpandedNodeId(Oven.Objects.TransferType_Alarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId TransferType_Simulation = new ExpandedNodeId(Oven.Objects.TransferType_Simulation, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity1 = new ExpandedNodeId(Oven.Objects.OvenType_Cavity1, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity1_State = new ExpandedNodeId(Oven.Objects.OvenType_Cavity1_State, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity1_Params = new ExpandedNodeId(Oven.Objects.OvenType_Cavity1_Params, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity1_Data = new ExpandedNodeId(Oven.Objects.OvenType_Cavity1_Data, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity1_AlarmData = new ExpandedNodeId(Oven.Objects.OvenType_Cavity1_AlarmData, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity1_Alarm = new ExpandedNodeId(Oven.Objects.OvenType_Cavity1_Alarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity2 = new ExpandedNodeId(Oven.Objects.OvenType_Cavity2, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity2_State = new ExpandedNodeId(Oven.Objects.OvenType_Cavity2_State, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity2_Params = new ExpandedNodeId(Oven.Objects.OvenType_Cavity2_Params, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity2_Data = new ExpandedNodeId(Oven.Objects.OvenType_Cavity2_Data, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity2_AlarmData = new ExpandedNodeId(Oven.Objects.OvenType_Cavity2_AlarmData, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity2_Alarm = new ExpandedNodeId(Oven.Objects.OvenType_Cavity2_Alarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity3 = new ExpandedNodeId(Oven.Objects.OvenType_Cavity3, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity3_State = new ExpandedNodeId(Oven.Objects.OvenType_Cavity3_State, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity3_Params = new ExpandedNodeId(Oven.Objects.OvenType_Cavity3_Params, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity3_Data = new ExpandedNodeId(Oven.Objects.OvenType_Cavity3_Data, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity3_AlarmData = new ExpandedNodeId(Oven.Objects.OvenType_Cavity3_AlarmData, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity3_Alarm = new ExpandedNodeId(Oven.Objects.OvenType_Cavity3_Alarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity4 = new ExpandedNodeId(Oven.Objects.OvenType_Cavity4, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity4_State = new ExpandedNodeId(Oven.Objects.OvenType_Cavity4_State, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity4_Params = new ExpandedNodeId(Oven.Objects.OvenType_Cavity4_Params, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity4_Data = new ExpandedNodeId(Oven.Objects.OvenType_Cavity4_Data, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity4_AlarmData = new ExpandedNodeId(Oven.Objects.OvenType_Cavity4_AlarmData, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity4_Alarm = new ExpandedNodeId(Oven.Objects.OvenType_Cavity4_Alarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity5 = new ExpandedNodeId(Oven.Objects.OvenType_Cavity5, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity5_State = new ExpandedNodeId(Oven.Objects.OvenType_Cavity5_State, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity5_Params = new ExpandedNodeId(Oven.Objects.OvenType_Cavity5_Params, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity5_Data = new ExpandedNodeId(Oven.Objects.OvenType_Cavity5_Data, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity5_AlarmData = new ExpandedNodeId(Oven.Objects.OvenType_Cavity5_AlarmData, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity5_Alarm = new ExpandedNodeId(Oven.Objects.OvenType_Cavity5_Alarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Simulation = new ExpandedNodeId(Oven.Objects.OvenType_Simulation, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId Baking = new ExpandedNodeId(Oven.Objects.Baking, Oven.Namespaces.Oven);
    }
    #endregion

    #region ObjectType Node Identifiers
    /// <remarks />
    /// <exclude />
    [System.CodeDom.Compiler.GeneratedCodeAttribute("Opc.Ua.ModelCompiler", "1.0.0.0")]
    public static partial class ObjectTypeIds
    {
        /// <remarks />
        public static readonly ExpandedNodeId BakingStateMachineType = new ExpandedNodeId(Oven.ObjectTypes.BakingStateMachineType, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityStateType = new ExpandedNodeId(Oven.ObjectTypes.CavityStateType, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityParamType = new ExpandedNodeId(Oven.ObjectTypes.CavityParamType, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityDataType = new ExpandedNodeId(Oven.ObjectTypes.CavityDataType, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityAlarmDataType = new ExpandedNodeId(Oven.ObjectTypes.CavityAlarmDataType, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityAlarmType = new ExpandedNodeId(Oven.ObjectTypes.CavityAlarmType, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityType = new ExpandedNodeId(Oven.ObjectTypes.CavityType, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadStateType = new ExpandedNodeId(Oven.ObjectTypes.OnloadStateType, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadAlarmType = new ExpandedNodeId(Oven.ObjectTypes.OnloadAlarmType, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadType = new ExpandedNodeId(Oven.ObjectTypes.OnloadType, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OffloadStateType = new ExpandedNodeId(Oven.ObjectTypes.OffloadStateType, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OffloadAlarmType = new ExpandedNodeId(Oven.ObjectTypes.OffloadAlarmType, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OffloadType = new ExpandedNodeId(Oven.ObjectTypes.OffloadType, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId TransferStateType = new ExpandedNodeId(Oven.ObjectTypes.TransferStateType, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId TransferAlarmType = new ExpandedNodeId(Oven.ObjectTypes.TransferAlarmType, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId TransferType = new ExpandedNodeId(Oven.ObjectTypes.TransferType, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType = new ExpandedNodeId(Oven.ObjectTypes.OvenType, Oven.Namespaces.Oven);
    }
    #endregion

    #region Variable Node Identifiers
    /// <remarks />
    /// <exclude />
    [System.CodeDom.Compiler.GeneratedCodeAttribute("Opc.Ua.ModelCompiler", "1.0.0.0")]
    public static partial class VariableIds
    {
        /// <remarks />
        public static readonly ExpandedNodeId BakingStateMachineType_CurrentState_Id = new ExpandedNodeId(Oven.Variables.BakingStateMachineType_CurrentState_Id, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId BakingStateMachineType_CurrentState_Number = new ExpandedNodeId(Oven.Variables.BakingStateMachineType_CurrentState_Number, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId BakingStateMachineType_LastTransition_Id = new ExpandedNodeId(Oven.Variables.BakingStateMachineType_LastTransition_Id, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId BakingStateMachineType_LastTransition_Number = new ExpandedNodeId(Oven.Variables.BakingStateMachineType_LastTransition_Number, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId BakingStateMachineType_LastTransition_TransitionTime = new ExpandedNodeId(Oven.Variables.BakingStateMachineType_LastTransition_TransitionTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId BakingStateMachineType_ProgramDiagnostic_CreateSessionId = new ExpandedNodeId(Oven.Variables.BakingStateMachineType_ProgramDiagnostic_CreateSessionId, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId BakingStateMachineType_ProgramDiagnostic_CreateClientName = new ExpandedNodeId(Oven.Variables.BakingStateMachineType_ProgramDiagnostic_CreateClientName, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId BakingStateMachineType_ProgramDiagnostic_InvocationCreationTime = new ExpandedNodeId(Oven.Variables.BakingStateMachineType_ProgramDiagnostic_InvocationCreationTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId BakingStateMachineType_ProgramDiagnostic_LastTransitionTime = new ExpandedNodeId(Oven.Variables.BakingStateMachineType_ProgramDiagnostic_LastTransitionTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId BakingStateMachineType_ProgramDiagnostic_LastMethodCall = new ExpandedNodeId(Oven.Variables.BakingStateMachineType_ProgramDiagnostic_LastMethodCall, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId BakingStateMachineType_ProgramDiagnostic_LastMethodSessionId = new ExpandedNodeId(Oven.Variables.BakingStateMachineType_ProgramDiagnostic_LastMethodSessionId, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId BakingStateMachineType_ProgramDiagnostic_LastMethodInputArguments = new ExpandedNodeId(Oven.Variables.BakingStateMachineType_ProgramDiagnostic_LastMethodInputArguments, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId BakingStateMachineType_ProgramDiagnostic_LastMethodOutputArguments = new ExpandedNodeId(Oven.Variables.BakingStateMachineType_ProgramDiagnostic_LastMethodOutputArguments, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId BakingStateMachineType_ProgramDiagnostic_LastMethodInputValues = new ExpandedNodeId(Oven.Variables.BakingStateMachineType_ProgramDiagnostic_LastMethodInputValues, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId BakingStateMachineType_ProgramDiagnostic_LastMethodOutputValues = new ExpandedNodeId(Oven.Variables.BakingStateMachineType_ProgramDiagnostic_LastMethodOutputValues, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId BakingStateMachineType_ProgramDiagnostic_LastMethodCallTime = new ExpandedNodeId(Oven.Variables.BakingStateMachineType_ProgramDiagnostic_LastMethodCallTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId BakingStateMachineType_ProgramDiagnostic_LastMethodReturnStatus = new ExpandedNodeId(Oven.Variables.BakingStateMachineType_ProgramDiagnostic_LastMethodReturnStatus, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId BakingStateMachineType_Halted_StateNumber = new ExpandedNodeId(Oven.Variables.BakingStateMachineType_Halted_StateNumber, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId BakingStateMachineType_Ready_StateNumber = new ExpandedNodeId(Oven.Variables.BakingStateMachineType_Ready_StateNumber, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId BakingStateMachineType_Running_StateNumber = new ExpandedNodeId(Oven.Variables.BakingStateMachineType_Running_StateNumber, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId BakingStateMachineType_Suspended_StateNumber = new ExpandedNodeId(Oven.Variables.BakingStateMachineType_Suspended_StateNumber, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId BakingStateMachineType_HaltedToReady_TransitionNumber = new ExpandedNodeId(Oven.Variables.BakingStateMachineType_HaltedToReady_TransitionNumber, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId BakingStateMachineType_ReadyToRunning_TransitionNumber = new ExpandedNodeId(Oven.Variables.BakingStateMachineType_ReadyToRunning_TransitionNumber, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId BakingStateMachineType_RunningToHalted_TransitionNumber = new ExpandedNodeId(Oven.Variables.BakingStateMachineType_RunningToHalted_TransitionNumber, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId BakingStateMachineType_RunningToReady_TransitionNumber = new ExpandedNodeId(Oven.Variables.BakingStateMachineType_RunningToReady_TransitionNumber, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId BakingStateMachineType_RunningToSuspended_TransitionNumber = new ExpandedNodeId(Oven.Variables.BakingStateMachineType_RunningToSuspended_TransitionNumber, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId BakingStateMachineType_SuspendedToRunning_TransitionNumber = new ExpandedNodeId(Oven.Variables.BakingStateMachineType_SuspendedToRunning_TransitionNumber, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId BakingStateMachineType_SuspendedToHalted_TransitionNumber = new ExpandedNodeId(Oven.Variables.BakingStateMachineType_SuspendedToHalted_TransitionNumber, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId BakingStateMachineType_SuspendedToReady_TransitionNumber = new ExpandedNodeId(Oven.Variables.BakingStateMachineType_SuspendedToReady_TransitionNumber, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId BakingStateMachineType_ReadyToHalted_TransitionNumber = new ExpandedNodeId(Oven.Variables.BakingStateMachineType_ReadyToHalted_TransitionNumber, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId BakingStateMachineType_UpdateRate = new ExpandedNodeId(Oven.Variables.BakingStateMachineType_UpdateRate, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityStateType_doorState = new ExpandedNodeId(Oven.Variables.CavityStateType_doorState, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityStateType_dwellState = new ExpandedNodeId(Oven.Variables.CavityStateType_dwellState, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityStateType_plateHeaterState = new ExpandedNodeId(Oven.Variables.CavityStateType_plateHeaterState, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityStateType_state = new ExpandedNodeId(Oven.Variables.CavityStateType_state, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityStateType_vacuumBreakerState = new ExpandedNodeId(Oven.Variables.CavityStateType_vacuumBreakerState, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityParamType_cycleBlowPressure = new ExpandedNodeId(Oven.Variables.CavityParamType_cycleBlowPressure, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityParamType_cycleBlowTime = new ExpandedNodeId(Oven.Variables.CavityParamType_cycleBlowTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityParamType_cycleHoldTime = new ExpandedNodeId(Oven.Variables.CavityParamType_cycleHoldTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityParamType_cycleInterval = new ExpandedNodeId(Oven.Variables.CavityParamType_cycleInterval, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityParamType_cycleTimes = new ExpandedNodeId(Oven.Variables.CavityParamType_cycleTimes, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityParamType_maxTemp = new ExpandedNodeId(Oven.Variables.CavityParamType_maxTemp, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityParamType_minTemp = new ExpandedNodeId(Oven.Variables.CavityParamType_minTemp, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityParamType_preheatBlowPressure = new ExpandedNodeId(Oven.Variables.CavityParamType_preheatBlowPressure, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityParamType_preheatPumpTime = new ExpandedNodeId(Oven.Variables.CavityParamType_preheatPumpTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityParamType_preheatTime = new ExpandedNodeId(Oven.Variables.CavityParamType_preheatTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityParamType_setTemp = new ExpandedNodeId(Oven.Variables.CavityParamType_setTemp, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityParamType_vacuumA = new ExpandedNodeId(Oven.Variables.CavityParamType_vacuumA, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityParamType_vacuumB = new ExpandedNodeId(Oven.Variables.CavityParamType_vacuumB, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityParamType_vacuumBreakerPressure = new ExpandedNodeId(Oven.Variables.CavityParamType_vacuumBreakerPressure, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityParamType_vacuumBreakerTime = new ExpandedNodeId(Oven.Variables.CavityParamType_vacuumBreakerTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityParamType_vacuumHoldTime = new ExpandedNodeId(Oven.Variables.CavityParamType_vacuumHoldTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityParamType_vacuumPumpTimeA = new ExpandedNodeId(Oven.Variables.CavityParamType_vacuumPumpTimeA, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityParamType_vacuumPumpTimeB = new ExpandedNodeId(Oven.Variables.CavityParamType_vacuumPumpTimeB, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityDataType_currentTemp = new ExpandedNodeId(Oven.Variables.CavityDataType_currentTemp, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityDataType_patrolTemp = new ExpandedNodeId(Oven.Variables.CavityDataType_patrolTemp, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityDataType_runningTime = new ExpandedNodeId(Oven.Variables.CavityDataType_runningTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityDataType_vacuum = new ExpandedNodeId(Oven.Variables.CavityDataType_vacuum, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityAlarmDataType_leftTempAlarm = new ExpandedNodeId(Oven.Variables.CavityAlarmDataType_leftTempAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityAlarmDataType_rightTempAlarm = new ExpandedNodeId(Oven.Variables.CavityAlarmDataType_rightTempAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityAlarmDataType_vacuumAlarmValue = new ExpandedNodeId(Oven.Variables.CavityAlarmDataType_vacuumAlarmValue, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityAlarmType_doorAlarm = new ExpandedNodeId(Oven.Variables.CavityAlarmType_doorAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityAlarmType_leftMechTempAlarm = new ExpandedNodeId(Oven.Variables.CavityAlarmType_leftMechTempAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityAlarmType_leftPlateDetectAlarm = new ExpandedNodeId(Oven.Variables.CavityAlarmType_leftPlateDetectAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityAlarmType_rightMechTempAlarm = new ExpandedNodeId(Oven.Variables.CavityAlarmType_rightMechTempAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityAlarmType_rightPlateDetectAlarm = new ExpandedNodeId(Oven.Variables.CavityAlarmType_rightPlateDetectAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityAlarmType_vacuumAlarm = new ExpandedNodeId(Oven.Variables.CavityAlarmType_vacuumAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityAlarmType_vacuumBreakerAlarm = new ExpandedNodeId(Oven.Variables.CavityAlarmType_vacuumBreakerAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityAlarmType_vacuumGauge1Alarm = new ExpandedNodeId(Oven.Variables.CavityAlarmType_vacuumGauge1Alarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityType_State_doorState = new ExpandedNodeId(Oven.Variables.CavityType_State_doorState, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityType_State_dwellState = new ExpandedNodeId(Oven.Variables.CavityType_State_dwellState, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityType_State_plateHeaterState = new ExpandedNodeId(Oven.Variables.CavityType_State_plateHeaterState, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityType_State_state = new ExpandedNodeId(Oven.Variables.CavityType_State_state, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityType_State_vacuumBreakerState = new ExpandedNodeId(Oven.Variables.CavityType_State_vacuumBreakerState, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityType_Params_cycleBlowPressure = new ExpandedNodeId(Oven.Variables.CavityType_Params_cycleBlowPressure, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityType_Params_cycleBlowTime = new ExpandedNodeId(Oven.Variables.CavityType_Params_cycleBlowTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityType_Params_cycleHoldTime = new ExpandedNodeId(Oven.Variables.CavityType_Params_cycleHoldTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityType_Params_cycleInterval = new ExpandedNodeId(Oven.Variables.CavityType_Params_cycleInterval, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityType_Params_cycleTimes = new ExpandedNodeId(Oven.Variables.CavityType_Params_cycleTimes, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityType_Params_maxTemp = new ExpandedNodeId(Oven.Variables.CavityType_Params_maxTemp, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityType_Params_minTemp = new ExpandedNodeId(Oven.Variables.CavityType_Params_minTemp, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityType_Params_preheatBlowPressure = new ExpandedNodeId(Oven.Variables.CavityType_Params_preheatBlowPressure, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityType_Params_preheatPumpTime = new ExpandedNodeId(Oven.Variables.CavityType_Params_preheatPumpTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityType_Params_preheatTime = new ExpandedNodeId(Oven.Variables.CavityType_Params_preheatTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityType_Params_setTemp = new ExpandedNodeId(Oven.Variables.CavityType_Params_setTemp, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityType_Params_vacuumA = new ExpandedNodeId(Oven.Variables.CavityType_Params_vacuumA, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityType_Params_vacuumB = new ExpandedNodeId(Oven.Variables.CavityType_Params_vacuumB, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityType_Params_vacuumBreakerPressure = new ExpandedNodeId(Oven.Variables.CavityType_Params_vacuumBreakerPressure, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityType_Params_vacuumBreakerTime = new ExpandedNodeId(Oven.Variables.CavityType_Params_vacuumBreakerTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityType_Params_vacuumHoldTime = new ExpandedNodeId(Oven.Variables.CavityType_Params_vacuumHoldTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityType_Params_vacuumPumpTimeA = new ExpandedNodeId(Oven.Variables.CavityType_Params_vacuumPumpTimeA, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityType_Params_vacuumPumpTimeB = new ExpandedNodeId(Oven.Variables.CavityType_Params_vacuumPumpTimeB, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityType_Data_currentTemp = new ExpandedNodeId(Oven.Variables.CavityType_Data_currentTemp, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityType_Data_patrolTemp = new ExpandedNodeId(Oven.Variables.CavityType_Data_patrolTemp, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityType_Data_runningTime = new ExpandedNodeId(Oven.Variables.CavityType_Data_runningTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityType_Data_vacuum = new ExpandedNodeId(Oven.Variables.CavityType_Data_vacuum, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityType_AlarmData_leftTempAlarm = new ExpandedNodeId(Oven.Variables.CavityType_AlarmData_leftTempAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityType_AlarmData_rightTempAlarm = new ExpandedNodeId(Oven.Variables.CavityType_AlarmData_rightTempAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityType_AlarmData_vacuumAlarmValue = new ExpandedNodeId(Oven.Variables.CavityType_AlarmData_vacuumAlarmValue, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityType_Alarm_doorAlarm = new ExpandedNodeId(Oven.Variables.CavityType_Alarm_doorAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityType_Alarm_leftMechTempAlarm = new ExpandedNodeId(Oven.Variables.CavityType_Alarm_leftMechTempAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityType_Alarm_leftPlateDetectAlarm = new ExpandedNodeId(Oven.Variables.CavityType_Alarm_leftPlateDetectAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityType_Alarm_rightMechTempAlarm = new ExpandedNodeId(Oven.Variables.CavityType_Alarm_rightMechTempAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityType_Alarm_rightPlateDetectAlarm = new ExpandedNodeId(Oven.Variables.CavityType_Alarm_rightPlateDetectAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityType_Alarm_vacuumAlarm = new ExpandedNodeId(Oven.Variables.CavityType_Alarm_vacuumAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityType_Alarm_vacuumBreakerAlarm = new ExpandedNodeId(Oven.Variables.CavityType_Alarm_vacuumBreakerAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId CavityType_Alarm_vacuumGauge1Alarm = new ExpandedNodeId(Oven.Variables.CavityType_Alarm_vacuumGauge1Alarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadStateType_state = new ExpandedNodeId(Oven.Variables.OnloadStateType_state, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadStateType_plat1PlateState = new ExpandedNodeId(Oven.Variables.OnloadStateType_plat1PlateState, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadStateType_plat2PlateState = new ExpandedNodeId(Oven.Variables.OnloadStateType_plat2PlateState, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadStateType_plat3PlateState = new ExpandedNodeId(Oven.Variables.OnloadStateType_plat3PlateState, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadStateType_plat1PlateBatNum = new ExpandedNodeId(Oven.Variables.OnloadStateType_plat1PlateBatNum, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadStateType_plat2PlateBatNum = new ExpandedNodeId(Oven.Variables.OnloadStateType_plat2PlateBatNum, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadStateType_plat3PlateBatNum = new ExpandedNodeId(Oven.Variables.OnloadStateType_plat3PlateBatNum, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadStateType_robotSafeState = new ExpandedNodeId(Oven.Variables.OnloadStateType_robotSafeState, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadStateType_bufPlat1State = new ExpandedNodeId(Oven.Variables.OnloadStateType_bufPlat1State, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadStateType_bufPlat2State = new ExpandedNodeId(Oven.Variables.OnloadStateType_bufPlat2State, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadStateType_bufPlat3State = new ExpandedNodeId(Oven.Variables.OnloadStateType_bufPlat3State, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadStateType_bufPlat4State = new ExpandedNodeId(Oven.Variables.OnloadStateType_bufPlat4State, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadStateType_bufPlat5State = new ExpandedNodeId(Oven.Variables.OnloadStateType_bufPlat5State, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadAlarmType_scanner1Alarm = new ExpandedNodeId(Oven.Variables.OnloadAlarmType_scanner1Alarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadAlarmType_scanner2Alarm = new ExpandedNodeId(Oven.Variables.OnloadAlarmType_scanner2Alarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadAlarmType_plateScannerAlarm = new ExpandedNodeId(Oven.Variables.OnloadAlarmType_plateScannerAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadAlarmType_robotAlarm = new ExpandedNodeId(Oven.Variables.OnloadAlarmType_robotAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadType_State_state = new ExpandedNodeId(Oven.Variables.OnloadType_State_state, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadType_State_plat1PlateState = new ExpandedNodeId(Oven.Variables.OnloadType_State_plat1PlateState, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadType_State_plat2PlateState = new ExpandedNodeId(Oven.Variables.OnloadType_State_plat2PlateState, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadType_State_plat3PlateState = new ExpandedNodeId(Oven.Variables.OnloadType_State_plat3PlateState, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadType_State_plat1PlateBatNum = new ExpandedNodeId(Oven.Variables.OnloadType_State_plat1PlateBatNum, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadType_State_plat2PlateBatNum = new ExpandedNodeId(Oven.Variables.OnloadType_State_plat2PlateBatNum, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadType_State_plat3PlateBatNum = new ExpandedNodeId(Oven.Variables.OnloadType_State_plat3PlateBatNum, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadType_State_robotSafeState = new ExpandedNodeId(Oven.Variables.OnloadType_State_robotSafeState, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadType_State_bufPlat1State = new ExpandedNodeId(Oven.Variables.OnloadType_State_bufPlat1State, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadType_State_bufPlat2State = new ExpandedNodeId(Oven.Variables.OnloadType_State_bufPlat2State, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadType_State_bufPlat3State = new ExpandedNodeId(Oven.Variables.OnloadType_State_bufPlat3State, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadType_State_bufPlat4State = new ExpandedNodeId(Oven.Variables.OnloadType_State_bufPlat4State, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadType_State_bufPlat5State = new ExpandedNodeId(Oven.Variables.OnloadType_State_bufPlat5State, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadType_Alarm_scanner1Alarm = new ExpandedNodeId(Oven.Variables.OnloadType_Alarm_scanner1Alarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadType_Alarm_scanner2Alarm = new ExpandedNodeId(Oven.Variables.OnloadType_Alarm_scanner2Alarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadType_Alarm_plateScannerAlarm = new ExpandedNodeId(Oven.Variables.OnloadType_Alarm_plateScannerAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadType_Alarm_robotAlarm = new ExpandedNodeId(Oven.Variables.OnloadType_Alarm_robotAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadType_Simulation_CurrentState = new ExpandedNodeId(Oven.Variables.OnloadType_Simulation_CurrentState, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadType_Simulation_CurrentState_Id = new ExpandedNodeId(Oven.Variables.OnloadType_Simulation_CurrentState_Id, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadType_Simulation_CurrentState_Number = new ExpandedNodeId(Oven.Variables.OnloadType_Simulation_CurrentState_Number, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadType_Simulation_LastTransition = new ExpandedNodeId(Oven.Variables.OnloadType_Simulation_LastTransition, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadType_Simulation_LastTransition_Id = new ExpandedNodeId(Oven.Variables.OnloadType_Simulation_LastTransition_Id, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadType_Simulation_LastTransition_Number = new ExpandedNodeId(Oven.Variables.OnloadType_Simulation_LastTransition_Number, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadType_Simulation_LastTransition_TransitionTime = new ExpandedNodeId(Oven.Variables.OnloadType_Simulation_LastTransition_TransitionTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadType_Simulation_Deletable = new ExpandedNodeId(Oven.Variables.OnloadType_Simulation_Deletable, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadType_Simulation_AutoDelete = new ExpandedNodeId(Oven.Variables.OnloadType_Simulation_AutoDelete, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadType_Simulation_RecycleCount = new ExpandedNodeId(Oven.Variables.OnloadType_Simulation_RecycleCount, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadType_Simulation_ProgramDiagnostic_CreateSessionId = new ExpandedNodeId(Oven.Variables.OnloadType_Simulation_ProgramDiagnostic_CreateSessionId, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadType_Simulation_ProgramDiagnostic_CreateClientName = new ExpandedNodeId(Oven.Variables.OnloadType_Simulation_ProgramDiagnostic_CreateClientName, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadType_Simulation_ProgramDiagnostic_InvocationCreationTime = new ExpandedNodeId(Oven.Variables.OnloadType_Simulation_ProgramDiagnostic_InvocationCreationTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadType_Simulation_ProgramDiagnostic_LastTransitionTime = new ExpandedNodeId(Oven.Variables.OnloadType_Simulation_ProgramDiagnostic_LastTransitionTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadType_Simulation_ProgramDiagnostic_LastMethodCall = new ExpandedNodeId(Oven.Variables.OnloadType_Simulation_ProgramDiagnostic_LastMethodCall, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadType_Simulation_ProgramDiagnostic_LastMethodSessionId = new ExpandedNodeId(Oven.Variables.OnloadType_Simulation_ProgramDiagnostic_LastMethodSessionId, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadType_Simulation_ProgramDiagnostic_LastMethodInputArguments = new ExpandedNodeId(Oven.Variables.OnloadType_Simulation_ProgramDiagnostic_LastMethodInputArguments, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadType_Simulation_ProgramDiagnostic_LastMethodOutputArguments = new ExpandedNodeId(Oven.Variables.OnloadType_Simulation_ProgramDiagnostic_LastMethodOutputArguments, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadType_Simulation_ProgramDiagnostic_LastMethodInputValues = new ExpandedNodeId(Oven.Variables.OnloadType_Simulation_ProgramDiagnostic_LastMethodInputValues, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadType_Simulation_ProgramDiagnostic_LastMethodOutputValues = new ExpandedNodeId(Oven.Variables.OnloadType_Simulation_ProgramDiagnostic_LastMethodOutputValues, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadType_Simulation_ProgramDiagnostic_LastMethodCallTime = new ExpandedNodeId(Oven.Variables.OnloadType_Simulation_ProgramDiagnostic_LastMethodCallTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadType_Simulation_ProgramDiagnostic_LastMethodReturnStatus = new ExpandedNodeId(Oven.Variables.OnloadType_Simulation_ProgramDiagnostic_LastMethodReturnStatus, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OnloadType_Simulation_UpdateRate = new ExpandedNodeId(Oven.Variables.OnloadType_Simulation_UpdateRate, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OffloadStateType_state = new ExpandedNodeId(Oven.Variables.OffloadStateType_state, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OffloadStateType_plat1PlateState = new ExpandedNodeId(Oven.Variables.OffloadStateType_plat1PlateState, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OffloadStateType_plat2PlateState = new ExpandedNodeId(Oven.Variables.OffloadStateType_plat2PlateState, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OffloadStateType_plat1PlateBatNum = new ExpandedNodeId(Oven.Variables.OffloadStateType_plat1PlateBatNum, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OffloadStateType_plat2PlateBatNum = new ExpandedNodeId(Oven.Variables.OffloadStateType_plat2PlateBatNum, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OffloadStateType_robotSafeState = new ExpandedNodeId(Oven.Variables.OffloadStateType_robotSafeState, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OffloadAlarmType_fingerAlarm = new ExpandedNodeId(Oven.Variables.OffloadAlarmType_fingerAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OffloadAlarmType_fingerCommAlarm = new ExpandedNodeId(Oven.Variables.OffloadAlarmType_fingerCommAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OffloadAlarmType_plat1Alarm = new ExpandedNodeId(Oven.Variables.OffloadAlarmType_plat1Alarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OffloadAlarmType_plat2Alarm = new ExpandedNodeId(Oven.Variables.OffloadAlarmType_plat2Alarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OffloadType_State_state = new ExpandedNodeId(Oven.Variables.OffloadType_State_state, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OffloadType_State_plat1PlateState = new ExpandedNodeId(Oven.Variables.OffloadType_State_plat1PlateState, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OffloadType_State_plat2PlateState = new ExpandedNodeId(Oven.Variables.OffloadType_State_plat2PlateState, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OffloadType_State_plat1PlateBatNum = new ExpandedNodeId(Oven.Variables.OffloadType_State_plat1PlateBatNum, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OffloadType_State_plat2PlateBatNum = new ExpandedNodeId(Oven.Variables.OffloadType_State_plat2PlateBatNum, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OffloadType_State_robotSafeState = new ExpandedNodeId(Oven.Variables.OffloadType_State_robotSafeState, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OffloadType_Alarm_fingerAlarm = new ExpandedNodeId(Oven.Variables.OffloadType_Alarm_fingerAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OffloadType_Alarm_fingerCommAlarm = new ExpandedNodeId(Oven.Variables.OffloadType_Alarm_fingerCommAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OffloadType_Alarm_plat1Alarm = new ExpandedNodeId(Oven.Variables.OffloadType_Alarm_plat1Alarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OffloadType_Alarm_plat2Alarm = new ExpandedNodeId(Oven.Variables.OffloadType_Alarm_plat2Alarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OffloadType_Simulation_CurrentState = new ExpandedNodeId(Oven.Variables.OffloadType_Simulation_CurrentState, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OffloadType_Simulation_CurrentState_Id = new ExpandedNodeId(Oven.Variables.OffloadType_Simulation_CurrentState_Id, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OffloadType_Simulation_CurrentState_Number = new ExpandedNodeId(Oven.Variables.OffloadType_Simulation_CurrentState_Number, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OffloadType_Simulation_LastTransition = new ExpandedNodeId(Oven.Variables.OffloadType_Simulation_LastTransition, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OffloadType_Simulation_LastTransition_Id = new ExpandedNodeId(Oven.Variables.OffloadType_Simulation_LastTransition_Id, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OffloadType_Simulation_LastTransition_Number = new ExpandedNodeId(Oven.Variables.OffloadType_Simulation_LastTransition_Number, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OffloadType_Simulation_LastTransition_TransitionTime = new ExpandedNodeId(Oven.Variables.OffloadType_Simulation_LastTransition_TransitionTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OffloadType_Simulation_Deletable = new ExpandedNodeId(Oven.Variables.OffloadType_Simulation_Deletable, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OffloadType_Simulation_AutoDelete = new ExpandedNodeId(Oven.Variables.OffloadType_Simulation_AutoDelete, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OffloadType_Simulation_RecycleCount = new ExpandedNodeId(Oven.Variables.OffloadType_Simulation_RecycleCount, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OffloadType_Simulation_ProgramDiagnostic_CreateSessionId = new ExpandedNodeId(Oven.Variables.OffloadType_Simulation_ProgramDiagnostic_CreateSessionId, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OffloadType_Simulation_ProgramDiagnostic_CreateClientName = new ExpandedNodeId(Oven.Variables.OffloadType_Simulation_ProgramDiagnostic_CreateClientName, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OffloadType_Simulation_ProgramDiagnostic_InvocationCreationTime = new ExpandedNodeId(Oven.Variables.OffloadType_Simulation_ProgramDiagnostic_InvocationCreationTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OffloadType_Simulation_ProgramDiagnostic_LastTransitionTime = new ExpandedNodeId(Oven.Variables.OffloadType_Simulation_ProgramDiagnostic_LastTransitionTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OffloadType_Simulation_ProgramDiagnostic_LastMethodCall = new ExpandedNodeId(Oven.Variables.OffloadType_Simulation_ProgramDiagnostic_LastMethodCall, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OffloadType_Simulation_ProgramDiagnostic_LastMethodSessionId = new ExpandedNodeId(Oven.Variables.OffloadType_Simulation_ProgramDiagnostic_LastMethodSessionId, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OffloadType_Simulation_ProgramDiagnostic_LastMethodInputArguments = new ExpandedNodeId(Oven.Variables.OffloadType_Simulation_ProgramDiagnostic_LastMethodInputArguments, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OffloadType_Simulation_ProgramDiagnostic_LastMethodOutputArguments = new ExpandedNodeId(Oven.Variables.OffloadType_Simulation_ProgramDiagnostic_LastMethodOutputArguments, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OffloadType_Simulation_ProgramDiagnostic_LastMethodInputValues = new ExpandedNodeId(Oven.Variables.OffloadType_Simulation_ProgramDiagnostic_LastMethodInputValues, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OffloadType_Simulation_ProgramDiagnostic_LastMethodOutputValues = new ExpandedNodeId(Oven.Variables.OffloadType_Simulation_ProgramDiagnostic_LastMethodOutputValues, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OffloadType_Simulation_ProgramDiagnostic_LastMethodCallTime = new ExpandedNodeId(Oven.Variables.OffloadType_Simulation_ProgramDiagnostic_LastMethodCallTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OffloadType_Simulation_ProgramDiagnostic_LastMethodReturnStatus = new ExpandedNodeId(Oven.Variables.OffloadType_Simulation_ProgramDiagnostic_LastMethodReturnStatus, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OffloadType_Simulation_UpdateRate = new ExpandedNodeId(Oven.Variables.OffloadType_Simulation_UpdateRate, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId TransferStateType_state = new ExpandedNodeId(Oven.Variables.TransferStateType_state, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId TransferStateType_robotSafeState = new ExpandedNodeId(Oven.Variables.TransferStateType_robotSafeState, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId TransferAlarmType_robotCommAlarm = new ExpandedNodeId(Oven.Variables.TransferAlarmType_robotCommAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId TransferAlarmType_robotAlarm = new ExpandedNodeId(Oven.Variables.TransferAlarmType_robotAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId TransferType_State_state = new ExpandedNodeId(Oven.Variables.TransferType_State_state, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId TransferType_State_robotSafeState = new ExpandedNodeId(Oven.Variables.TransferType_State_robotSafeState, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId TransferType_Alarm_robotCommAlarm = new ExpandedNodeId(Oven.Variables.TransferType_Alarm_robotCommAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId TransferType_Alarm_robotAlarm = new ExpandedNodeId(Oven.Variables.TransferType_Alarm_robotAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId TransferType_Simulation_CurrentState = new ExpandedNodeId(Oven.Variables.TransferType_Simulation_CurrentState, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId TransferType_Simulation_CurrentState_Id = new ExpandedNodeId(Oven.Variables.TransferType_Simulation_CurrentState_Id, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId TransferType_Simulation_CurrentState_Number = new ExpandedNodeId(Oven.Variables.TransferType_Simulation_CurrentState_Number, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId TransferType_Simulation_LastTransition = new ExpandedNodeId(Oven.Variables.TransferType_Simulation_LastTransition, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId TransferType_Simulation_LastTransition_Id = new ExpandedNodeId(Oven.Variables.TransferType_Simulation_LastTransition_Id, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId TransferType_Simulation_LastTransition_Number = new ExpandedNodeId(Oven.Variables.TransferType_Simulation_LastTransition_Number, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId TransferType_Simulation_LastTransition_TransitionTime = new ExpandedNodeId(Oven.Variables.TransferType_Simulation_LastTransition_TransitionTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId TransferType_Simulation_Deletable = new ExpandedNodeId(Oven.Variables.TransferType_Simulation_Deletable, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId TransferType_Simulation_AutoDelete = new ExpandedNodeId(Oven.Variables.TransferType_Simulation_AutoDelete, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId TransferType_Simulation_RecycleCount = new ExpandedNodeId(Oven.Variables.TransferType_Simulation_RecycleCount, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId TransferType_Simulation_ProgramDiagnostic_CreateSessionId = new ExpandedNodeId(Oven.Variables.TransferType_Simulation_ProgramDiagnostic_CreateSessionId, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId TransferType_Simulation_ProgramDiagnostic_CreateClientName = new ExpandedNodeId(Oven.Variables.TransferType_Simulation_ProgramDiagnostic_CreateClientName, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId TransferType_Simulation_ProgramDiagnostic_InvocationCreationTime = new ExpandedNodeId(Oven.Variables.TransferType_Simulation_ProgramDiagnostic_InvocationCreationTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId TransferType_Simulation_ProgramDiagnostic_LastTransitionTime = new ExpandedNodeId(Oven.Variables.TransferType_Simulation_ProgramDiagnostic_LastTransitionTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId TransferType_Simulation_ProgramDiagnostic_LastMethodCall = new ExpandedNodeId(Oven.Variables.TransferType_Simulation_ProgramDiagnostic_LastMethodCall, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId TransferType_Simulation_ProgramDiagnostic_LastMethodSessionId = new ExpandedNodeId(Oven.Variables.TransferType_Simulation_ProgramDiagnostic_LastMethodSessionId, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId TransferType_Simulation_ProgramDiagnostic_LastMethodInputArguments = new ExpandedNodeId(Oven.Variables.TransferType_Simulation_ProgramDiagnostic_LastMethodInputArguments, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId TransferType_Simulation_ProgramDiagnostic_LastMethodOutputArguments = new ExpandedNodeId(Oven.Variables.TransferType_Simulation_ProgramDiagnostic_LastMethodOutputArguments, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId TransferType_Simulation_ProgramDiagnostic_LastMethodInputValues = new ExpandedNodeId(Oven.Variables.TransferType_Simulation_ProgramDiagnostic_LastMethodInputValues, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId TransferType_Simulation_ProgramDiagnostic_LastMethodOutputValues = new ExpandedNodeId(Oven.Variables.TransferType_Simulation_ProgramDiagnostic_LastMethodOutputValues, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId TransferType_Simulation_ProgramDiagnostic_LastMethodCallTime = new ExpandedNodeId(Oven.Variables.TransferType_Simulation_ProgramDiagnostic_LastMethodCallTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId TransferType_Simulation_ProgramDiagnostic_LastMethodReturnStatus = new ExpandedNodeId(Oven.Variables.TransferType_Simulation_ProgramDiagnostic_LastMethodReturnStatus, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId TransferType_Simulation_UpdateRate = new ExpandedNodeId(Oven.Variables.TransferType_Simulation_UpdateRate, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity1_State_doorState = new ExpandedNodeId(Oven.Variables.OvenType_Cavity1_State_doorState, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity1_State_dwellState = new ExpandedNodeId(Oven.Variables.OvenType_Cavity1_State_dwellState, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity1_State_plateHeaterState = new ExpandedNodeId(Oven.Variables.OvenType_Cavity1_State_plateHeaterState, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity1_State_state = new ExpandedNodeId(Oven.Variables.OvenType_Cavity1_State_state, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity1_State_vacuumBreakerState = new ExpandedNodeId(Oven.Variables.OvenType_Cavity1_State_vacuumBreakerState, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity1_Params_cycleBlowPressure = new ExpandedNodeId(Oven.Variables.OvenType_Cavity1_Params_cycleBlowPressure, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity1_Params_cycleBlowTime = new ExpandedNodeId(Oven.Variables.OvenType_Cavity1_Params_cycleBlowTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity1_Params_cycleHoldTime = new ExpandedNodeId(Oven.Variables.OvenType_Cavity1_Params_cycleHoldTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity1_Params_cycleInterval = new ExpandedNodeId(Oven.Variables.OvenType_Cavity1_Params_cycleInterval, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity1_Params_cycleTimes = new ExpandedNodeId(Oven.Variables.OvenType_Cavity1_Params_cycleTimes, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity1_Params_maxTemp = new ExpandedNodeId(Oven.Variables.OvenType_Cavity1_Params_maxTemp, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity1_Params_minTemp = new ExpandedNodeId(Oven.Variables.OvenType_Cavity1_Params_minTemp, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity1_Params_preheatBlowPressure = new ExpandedNodeId(Oven.Variables.OvenType_Cavity1_Params_preheatBlowPressure, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity1_Params_preheatPumpTime = new ExpandedNodeId(Oven.Variables.OvenType_Cavity1_Params_preheatPumpTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity1_Params_preheatTime = new ExpandedNodeId(Oven.Variables.OvenType_Cavity1_Params_preheatTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity1_Params_setTemp = new ExpandedNodeId(Oven.Variables.OvenType_Cavity1_Params_setTemp, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity1_Params_vacuumA = new ExpandedNodeId(Oven.Variables.OvenType_Cavity1_Params_vacuumA, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity1_Params_vacuumB = new ExpandedNodeId(Oven.Variables.OvenType_Cavity1_Params_vacuumB, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity1_Params_vacuumBreakerPressure = new ExpandedNodeId(Oven.Variables.OvenType_Cavity1_Params_vacuumBreakerPressure, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity1_Params_vacuumBreakerTime = new ExpandedNodeId(Oven.Variables.OvenType_Cavity1_Params_vacuumBreakerTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity1_Params_vacuumHoldTime = new ExpandedNodeId(Oven.Variables.OvenType_Cavity1_Params_vacuumHoldTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity1_Params_vacuumPumpTimeA = new ExpandedNodeId(Oven.Variables.OvenType_Cavity1_Params_vacuumPumpTimeA, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity1_Params_vacuumPumpTimeB = new ExpandedNodeId(Oven.Variables.OvenType_Cavity1_Params_vacuumPumpTimeB, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity1_Data_currentTemp = new ExpandedNodeId(Oven.Variables.OvenType_Cavity1_Data_currentTemp, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity1_Data_patrolTemp = new ExpandedNodeId(Oven.Variables.OvenType_Cavity1_Data_patrolTemp, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity1_Data_runningTime = new ExpandedNodeId(Oven.Variables.OvenType_Cavity1_Data_runningTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity1_Data_vacuum = new ExpandedNodeId(Oven.Variables.OvenType_Cavity1_Data_vacuum, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity1_AlarmData_leftTempAlarm = new ExpandedNodeId(Oven.Variables.OvenType_Cavity1_AlarmData_leftTempAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity1_AlarmData_rightTempAlarm = new ExpandedNodeId(Oven.Variables.OvenType_Cavity1_AlarmData_rightTempAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity1_AlarmData_vacuumAlarmValue = new ExpandedNodeId(Oven.Variables.OvenType_Cavity1_AlarmData_vacuumAlarmValue, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity1_Alarm_doorAlarm = new ExpandedNodeId(Oven.Variables.OvenType_Cavity1_Alarm_doorAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity1_Alarm_leftMechTempAlarm = new ExpandedNodeId(Oven.Variables.OvenType_Cavity1_Alarm_leftMechTempAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity1_Alarm_leftPlateDetectAlarm = new ExpandedNodeId(Oven.Variables.OvenType_Cavity1_Alarm_leftPlateDetectAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity1_Alarm_rightMechTempAlarm = new ExpandedNodeId(Oven.Variables.OvenType_Cavity1_Alarm_rightMechTempAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity1_Alarm_rightPlateDetectAlarm = new ExpandedNodeId(Oven.Variables.OvenType_Cavity1_Alarm_rightPlateDetectAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity1_Alarm_vacuumAlarm = new ExpandedNodeId(Oven.Variables.OvenType_Cavity1_Alarm_vacuumAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity1_Alarm_vacuumBreakerAlarm = new ExpandedNodeId(Oven.Variables.OvenType_Cavity1_Alarm_vacuumBreakerAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity1_Alarm_vacuumGauge1Alarm = new ExpandedNodeId(Oven.Variables.OvenType_Cavity1_Alarm_vacuumGauge1Alarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity2_State_doorState = new ExpandedNodeId(Oven.Variables.OvenType_Cavity2_State_doorState, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity2_State_dwellState = new ExpandedNodeId(Oven.Variables.OvenType_Cavity2_State_dwellState, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity2_State_plateHeaterState = new ExpandedNodeId(Oven.Variables.OvenType_Cavity2_State_plateHeaterState, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity2_State_state = new ExpandedNodeId(Oven.Variables.OvenType_Cavity2_State_state, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity2_State_vacuumBreakerState = new ExpandedNodeId(Oven.Variables.OvenType_Cavity2_State_vacuumBreakerState, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity2_Params_cycleBlowPressure = new ExpandedNodeId(Oven.Variables.OvenType_Cavity2_Params_cycleBlowPressure, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity2_Params_cycleBlowTime = new ExpandedNodeId(Oven.Variables.OvenType_Cavity2_Params_cycleBlowTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity2_Params_cycleHoldTime = new ExpandedNodeId(Oven.Variables.OvenType_Cavity2_Params_cycleHoldTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity2_Params_cycleInterval = new ExpandedNodeId(Oven.Variables.OvenType_Cavity2_Params_cycleInterval, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity2_Params_cycleTimes = new ExpandedNodeId(Oven.Variables.OvenType_Cavity2_Params_cycleTimes, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity2_Params_maxTemp = new ExpandedNodeId(Oven.Variables.OvenType_Cavity2_Params_maxTemp, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity2_Params_minTemp = new ExpandedNodeId(Oven.Variables.OvenType_Cavity2_Params_minTemp, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity2_Params_preheatBlowPressure = new ExpandedNodeId(Oven.Variables.OvenType_Cavity2_Params_preheatBlowPressure, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity2_Params_preheatPumpTime = new ExpandedNodeId(Oven.Variables.OvenType_Cavity2_Params_preheatPumpTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity2_Params_preheatTime = new ExpandedNodeId(Oven.Variables.OvenType_Cavity2_Params_preheatTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity2_Params_setTemp = new ExpandedNodeId(Oven.Variables.OvenType_Cavity2_Params_setTemp, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity2_Params_vacuumA = new ExpandedNodeId(Oven.Variables.OvenType_Cavity2_Params_vacuumA, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity2_Params_vacuumB = new ExpandedNodeId(Oven.Variables.OvenType_Cavity2_Params_vacuumB, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity2_Params_vacuumBreakerPressure = new ExpandedNodeId(Oven.Variables.OvenType_Cavity2_Params_vacuumBreakerPressure, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity2_Params_vacuumBreakerTime = new ExpandedNodeId(Oven.Variables.OvenType_Cavity2_Params_vacuumBreakerTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity2_Params_vacuumHoldTime = new ExpandedNodeId(Oven.Variables.OvenType_Cavity2_Params_vacuumHoldTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity2_Params_vacuumPumpTimeA = new ExpandedNodeId(Oven.Variables.OvenType_Cavity2_Params_vacuumPumpTimeA, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity2_Params_vacuumPumpTimeB = new ExpandedNodeId(Oven.Variables.OvenType_Cavity2_Params_vacuumPumpTimeB, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity2_Data_currentTemp = new ExpandedNodeId(Oven.Variables.OvenType_Cavity2_Data_currentTemp, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity2_Data_patrolTemp = new ExpandedNodeId(Oven.Variables.OvenType_Cavity2_Data_patrolTemp, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity2_Data_runningTime = new ExpandedNodeId(Oven.Variables.OvenType_Cavity2_Data_runningTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity2_Data_vacuum = new ExpandedNodeId(Oven.Variables.OvenType_Cavity2_Data_vacuum, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity2_AlarmData_leftTempAlarm = new ExpandedNodeId(Oven.Variables.OvenType_Cavity2_AlarmData_leftTempAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity2_AlarmData_rightTempAlarm = new ExpandedNodeId(Oven.Variables.OvenType_Cavity2_AlarmData_rightTempAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity2_AlarmData_vacuumAlarmValue = new ExpandedNodeId(Oven.Variables.OvenType_Cavity2_AlarmData_vacuumAlarmValue, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity2_Alarm_doorAlarm = new ExpandedNodeId(Oven.Variables.OvenType_Cavity2_Alarm_doorAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity2_Alarm_leftMechTempAlarm = new ExpandedNodeId(Oven.Variables.OvenType_Cavity2_Alarm_leftMechTempAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity2_Alarm_leftPlateDetectAlarm = new ExpandedNodeId(Oven.Variables.OvenType_Cavity2_Alarm_leftPlateDetectAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity2_Alarm_rightMechTempAlarm = new ExpandedNodeId(Oven.Variables.OvenType_Cavity2_Alarm_rightMechTempAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity2_Alarm_rightPlateDetectAlarm = new ExpandedNodeId(Oven.Variables.OvenType_Cavity2_Alarm_rightPlateDetectAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity2_Alarm_vacuumAlarm = new ExpandedNodeId(Oven.Variables.OvenType_Cavity2_Alarm_vacuumAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity2_Alarm_vacuumBreakerAlarm = new ExpandedNodeId(Oven.Variables.OvenType_Cavity2_Alarm_vacuumBreakerAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity2_Alarm_vacuumGauge1Alarm = new ExpandedNodeId(Oven.Variables.OvenType_Cavity2_Alarm_vacuumGauge1Alarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity3_State_doorState = new ExpandedNodeId(Oven.Variables.OvenType_Cavity3_State_doorState, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity3_State_dwellState = new ExpandedNodeId(Oven.Variables.OvenType_Cavity3_State_dwellState, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity3_State_plateHeaterState = new ExpandedNodeId(Oven.Variables.OvenType_Cavity3_State_plateHeaterState, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity3_State_state = new ExpandedNodeId(Oven.Variables.OvenType_Cavity3_State_state, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity3_State_vacuumBreakerState = new ExpandedNodeId(Oven.Variables.OvenType_Cavity3_State_vacuumBreakerState, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity3_Params_cycleBlowPressure = new ExpandedNodeId(Oven.Variables.OvenType_Cavity3_Params_cycleBlowPressure, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity3_Params_cycleBlowTime = new ExpandedNodeId(Oven.Variables.OvenType_Cavity3_Params_cycleBlowTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity3_Params_cycleHoldTime = new ExpandedNodeId(Oven.Variables.OvenType_Cavity3_Params_cycleHoldTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity3_Params_cycleInterval = new ExpandedNodeId(Oven.Variables.OvenType_Cavity3_Params_cycleInterval, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity3_Params_cycleTimes = new ExpandedNodeId(Oven.Variables.OvenType_Cavity3_Params_cycleTimes, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity3_Params_maxTemp = new ExpandedNodeId(Oven.Variables.OvenType_Cavity3_Params_maxTemp, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity3_Params_minTemp = new ExpandedNodeId(Oven.Variables.OvenType_Cavity3_Params_minTemp, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity3_Params_preheatBlowPressure = new ExpandedNodeId(Oven.Variables.OvenType_Cavity3_Params_preheatBlowPressure, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity3_Params_preheatPumpTime = new ExpandedNodeId(Oven.Variables.OvenType_Cavity3_Params_preheatPumpTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity3_Params_preheatTime = new ExpandedNodeId(Oven.Variables.OvenType_Cavity3_Params_preheatTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity3_Params_setTemp = new ExpandedNodeId(Oven.Variables.OvenType_Cavity3_Params_setTemp, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity3_Params_vacuumA = new ExpandedNodeId(Oven.Variables.OvenType_Cavity3_Params_vacuumA, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity3_Params_vacuumB = new ExpandedNodeId(Oven.Variables.OvenType_Cavity3_Params_vacuumB, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity3_Params_vacuumBreakerPressure = new ExpandedNodeId(Oven.Variables.OvenType_Cavity3_Params_vacuumBreakerPressure, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity3_Params_vacuumBreakerTime = new ExpandedNodeId(Oven.Variables.OvenType_Cavity3_Params_vacuumBreakerTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity3_Params_vacuumHoldTime = new ExpandedNodeId(Oven.Variables.OvenType_Cavity3_Params_vacuumHoldTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity3_Params_vacuumPumpTimeA = new ExpandedNodeId(Oven.Variables.OvenType_Cavity3_Params_vacuumPumpTimeA, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity3_Params_vacuumPumpTimeB = new ExpandedNodeId(Oven.Variables.OvenType_Cavity3_Params_vacuumPumpTimeB, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity3_Data_currentTemp = new ExpandedNodeId(Oven.Variables.OvenType_Cavity3_Data_currentTemp, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity3_Data_patrolTemp = new ExpandedNodeId(Oven.Variables.OvenType_Cavity3_Data_patrolTemp, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity3_Data_runningTime = new ExpandedNodeId(Oven.Variables.OvenType_Cavity3_Data_runningTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity3_Data_vacuum = new ExpandedNodeId(Oven.Variables.OvenType_Cavity3_Data_vacuum, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity3_AlarmData_leftTempAlarm = new ExpandedNodeId(Oven.Variables.OvenType_Cavity3_AlarmData_leftTempAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity3_AlarmData_rightTempAlarm = new ExpandedNodeId(Oven.Variables.OvenType_Cavity3_AlarmData_rightTempAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity3_AlarmData_vacuumAlarmValue = new ExpandedNodeId(Oven.Variables.OvenType_Cavity3_AlarmData_vacuumAlarmValue, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity3_Alarm_doorAlarm = new ExpandedNodeId(Oven.Variables.OvenType_Cavity3_Alarm_doorAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity3_Alarm_leftMechTempAlarm = new ExpandedNodeId(Oven.Variables.OvenType_Cavity3_Alarm_leftMechTempAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity3_Alarm_leftPlateDetectAlarm = new ExpandedNodeId(Oven.Variables.OvenType_Cavity3_Alarm_leftPlateDetectAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity3_Alarm_rightMechTempAlarm = new ExpandedNodeId(Oven.Variables.OvenType_Cavity3_Alarm_rightMechTempAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity3_Alarm_rightPlateDetectAlarm = new ExpandedNodeId(Oven.Variables.OvenType_Cavity3_Alarm_rightPlateDetectAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity3_Alarm_vacuumAlarm = new ExpandedNodeId(Oven.Variables.OvenType_Cavity3_Alarm_vacuumAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity3_Alarm_vacuumBreakerAlarm = new ExpandedNodeId(Oven.Variables.OvenType_Cavity3_Alarm_vacuumBreakerAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity3_Alarm_vacuumGauge1Alarm = new ExpandedNodeId(Oven.Variables.OvenType_Cavity3_Alarm_vacuumGauge1Alarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity4_State_doorState = new ExpandedNodeId(Oven.Variables.OvenType_Cavity4_State_doorState, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity4_State_dwellState = new ExpandedNodeId(Oven.Variables.OvenType_Cavity4_State_dwellState, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity4_State_plateHeaterState = new ExpandedNodeId(Oven.Variables.OvenType_Cavity4_State_plateHeaterState, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity4_State_state = new ExpandedNodeId(Oven.Variables.OvenType_Cavity4_State_state, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity4_State_vacuumBreakerState = new ExpandedNodeId(Oven.Variables.OvenType_Cavity4_State_vacuumBreakerState, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity4_Params_cycleBlowPressure = new ExpandedNodeId(Oven.Variables.OvenType_Cavity4_Params_cycleBlowPressure, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity4_Params_cycleBlowTime = new ExpandedNodeId(Oven.Variables.OvenType_Cavity4_Params_cycleBlowTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity4_Params_cycleHoldTime = new ExpandedNodeId(Oven.Variables.OvenType_Cavity4_Params_cycleHoldTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity4_Params_cycleInterval = new ExpandedNodeId(Oven.Variables.OvenType_Cavity4_Params_cycleInterval, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity4_Params_cycleTimes = new ExpandedNodeId(Oven.Variables.OvenType_Cavity4_Params_cycleTimes, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity4_Params_maxTemp = new ExpandedNodeId(Oven.Variables.OvenType_Cavity4_Params_maxTemp, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity4_Params_minTemp = new ExpandedNodeId(Oven.Variables.OvenType_Cavity4_Params_minTemp, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity4_Params_preheatBlowPressure = new ExpandedNodeId(Oven.Variables.OvenType_Cavity4_Params_preheatBlowPressure, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity4_Params_preheatPumpTime = new ExpandedNodeId(Oven.Variables.OvenType_Cavity4_Params_preheatPumpTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity4_Params_preheatTime = new ExpandedNodeId(Oven.Variables.OvenType_Cavity4_Params_preheatTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity4_Params_setTemp = new ExpandedNodeId(Oven.Variables.OvenType_Cavity4_Params_setTemp, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity4_Params_vacuumA = new ExpandedNodeId(Oven.Variables.OvenType_Cavity4_Params_vacuumA, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity4_Params_vacuumB = new ExpandedNodeId(Oven.Variables.OvenType_Cavity4_Params_vacuumB, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity4_Params_vacuumBreakerPressure = new ExpandedNodeId(Oven.Variables.OvenType_Cavity4_Params_vacuumBreakerPressure, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity4_Params_vacuumBreakerTime = new ExpandedNodeId(Oven.Variables.OvenType_Cavity4_Params_vacuumBreakerTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity4_Params_vacuumHoldTime = new ExpandedNodeId(Oven.Variables.OvenType_Cavity4_Params_vacuumHoldTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity4_Params_vacuumPumpTimeA = new ExpandedNodeId(Oven.Variables.OvenType_Cavity4_Params_vacuumPumpTimeA, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity4_Params_vacuumPumpTimeB = new ExpandedNodeId(Oven.Variables.OvenType_Cavity4_Params_vacuumPumpTimeB, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity4_Data_currentTemp = new ExpandedNodeId(Oven.Variables.OvenType_Cavity4_Data_currentTemp, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity4_Data_patrolTemp = new ExpandedNodeId(Oven.Variables.OvenType_Cavity4_Data_patrolTemp, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity4_Data_runningTime = new ExpandedNodeId(Oven.Variables.OvenType_Cavity4_Data_runningTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity4_Data_vacuum = new ExpandedNodeId(Oven.Variables.OvenType_Cavity4_Data_vacuum, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity4_AlarmData_leftTempAlarm = new ExpandedNodeId(Oven.Variables.OvenType_Cavity4_AlarmData_leftTempAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity4_AlarmData_rightTempAlarm = new ExpandedNodeId(Oven.Variables.OvenType_Cavity4_AlarmData_rightTempAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity4_AlarmData_vacuumAlarmValue = new ExpandedNodeId(Oven.Variables.OvenType_Cavity4_AlarmData_vacuumAlarmValue, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity4_Alarm_doorAlarm = new ExpandedNodeId(Oven.Variables.OvenType_Cavity4_Alarm_doorAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity4_Alarm_leftMechTempAlarm = new ExpandedNodeId(Oven.Variables.OvenType_Cavity4_Alarm_leftMechTempAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity4_Alarm_leftPlateDetectAlarm = new ExpandedNodeId(Oven.Variables.OvenType_Cavity4_Alarm_leftPlateDetectAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity4_Alarm_rightMechTempAlarm = new ExpandedNodeId(Oven.Variables.OvenType_Cavity4_Alarm_rightMechTempAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity4_Alarm_rightPlateDetectAlarm = new ExpandedNodeId(Oven.Variables.OvenType_Cavity4_Alarm_rightPlateDetectAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity4_Alarm_vacuumAlarm = new ExpandedNodeId(Oven.Variables.OvenType_Cavity4_Alarm_vacuumAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity4_Alarm_vacuumBreakerAlarm = new ExpandedNodeId(Oven.Variables.OvenType_Cavity4_Alarm_vacuumBreakerAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity4_Alarm_vacuumGauge1Alarm = new ExpandedNodeId(Oven.Variables.OvenType_Cavity4_Alarm_vacuumGauge1Alarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity5_State_doorState = new ExpandedNodeId(Oven.Variables.OvenType_Cavity5_State_doorState, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity5_State_dwellState = new ExpandedNodeId(Oven.Variables.OvenType_Cavity5_State_dwellState, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity5_State_plateHeaterState = new ExpandedNodeId(Oven.Variables.OvenType_Cavity5_State_plateHeaterState, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity5_State_state = new ExpandedNodeId(Oven.Variables.OvenType_Cavity5_State_state, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity5_State_vacuumBreakerState = new ExpandedNodeId(Oven.Variables.OvenType_Cavity5_State_vacuumBreakerState, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity5_Params_cycleBlowPressure = new ExpandedNodeId(Oven.Variables.OvenType_Cavity5_Params_cycleBlowPressure, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity5_Params_cycleBlowTime = new ExpandedNodeId(Oven.Variables.OvenType_Cavity5_Params_cycleBlowTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity5_Params_cycleHoldTime = new ExpandedNodeId(Oven.Variables.OvenType_Cavity5_Params_cycleHoldTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity5_Params_cycleInterval = new ExpandedNodeId(Oven.Variables.OvenType_Cavity5_Params_cycleInterval, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity5_Params_cycleTimes = new ExpandedNodeId(Oven.Variables.OvenType_Cavity5_Params_cycleTimes, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity5_Params_maxTemp = new ExpandedNodeId(Oven.Variables.OvenType_Cavity5_Params_maxTemp, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity5_Params_minTemp = new ExpandedNodeId(Oven.Variables.OvenType_Cavity5_Params_minTemp, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity5_Params_preheatBlowPressure = new ExpandedNodeId(Oven.Variables.OvenType_Cavity5_Params_preheatBlowPressure, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity5_Params_preheatPumpTime = new ExpandedNodeId(Oven.Variables.OvenType_Cavity5_Params_preheatPumpTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity5_Params_preheatTime = new ExpandedNodeId(Oven.Variables.OvenType_Cavity5_Params_preheatTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity5_Params_setTemp = new ExpandedNodeId(Oven.Variables.OvenType_Cavity5_Params_setTemp, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity5_Params_vacuumA = new ExpandedNodeId(Oven.Variables.OvenType_Cavity5_Params_vacuumA, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity5_Params_vacuumB = new ExpandedNodeId(Oven.Variables.OvenType_Cavity5_Params_vacuumB, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity5_Params_vacuumBreakerPressure = new ExpandedNodeId(Oven.Variables.OvenType_Cavity5_Params_vacuumBreakerPressure, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity5_Params_vacuumBreakerTime = new ExpandedNodeId(Oven.Variables.OvenType_Cavity5_Params_vacuumBreakerTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity5_Params_vacuumHoldTime = new ExpandedNodeId(Oven.Variables.OvenType_Cavity5_Params_vacuumHoldTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity5_Params_vacuumPumpTimeA = new ExpandedNodeId(Oven.Variables.OvenType_Cavity5_Params_vacuumPumpTimeA, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity5_Params_vacuumPumpTimeB = new ExpandedNodeId(Oven.Variables.OvenType_Cavity5_Params_vacuumPumpTimeB, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity5_Data_currentTemp = new ExpandedNodeId(Oven.Variables.OvenType_Cavity5_Data_currentTemp, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity5_Data_patrolTemp = new ExpandedNodeId(Oven.Variables.OvenType_Cavity5_Data_patrolTemp, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity5_Data_runningTime = new ExpandedNodeId(Oven.Variables.OvenType_Cavity5_Data_runningTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity5_Data_vacuum = new ExpandedNodeId(Oven.Variables.OvenType_Cavity5_Data_vacuum, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity5_AlarmData_leftTempAlarm = new ExpandedNodeId(Oven.Variables.OvenType_Cavity5_AlarmData_leftTempAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity5_AlarmData_rightTempAlarm = new ExpandedNodeId(Oven.Variables.OvenType_Cavity5_AlarmData_rightTempAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity5_AlarmData_vacuumAlarmValue = new ExpandedNodeId(Oven.Variables.OvenType_Cavity5_AlarmData_vacuumAlarmValue, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity5_Alarm_doorAlarm = new ExpandedNodeId(Oven.Variables.OvenType_Cavity5_Alarm_doorAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity5_Alarm_leftMechTempAlarm = new ExpandedNodeId(Oven.Variables.OvenType_Cavity5_Alarm_leftMechTempAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity5_Alarm_leftPlateDetectAlarm = new ExpandedNodeId(Oven.Variables.OvenType_Cavity5_Alarm_leftPlateDetectAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity5_Alarm_rightMechTempAlarm = new ExpandedNodeId(Oven.Variables.OvenType_Cavity5_Alarm_rightMechTempAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity5_Alarm_rightPlateDetectAlarm = new ExpandedNodeId(Oven.Variables.OvenType_Cavity5_Alarm_rightPlateDetectAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity5_Alarm_vacuumAlarm = new ExpandedNodeId(Oven.Variables.OvenType_Cavity5_Alarm_vacuumAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity5_Alarm_vacuumBreakerAlarm = new ExpandedNodeId(Oven.Variables.OvenType_Cavity5_Alarm_vacuumBreakerAlarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Cavity5_Alarm_vacuumGauge1Alarm = new ExpandedNodeId(Oven.Variables.OvenType_Cavity5_Alarm_vacuumGauge1Alarm, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Simulation_CurrentState = new ExpandedNodeId(Oven.Variables.OvenType_Simulation_CurrentState, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Simulation_CurrentState_Id = new ExpandedNodeId(Oven.Variables.OvenType_Simulation_CurrentState_Id, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Simulation_CurrentState_Number = new ExpandedNodeId(Oven.Variables.OvenType_Simulation_CurrentState_Number, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Simulation_LastTransition = new ExpandedNodeId(Oven.Variables.OvenType_Simulation_LastTransition, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Simulation_LastTransition_Id = new ExpandedNodeId(Oven.Variables.OvenType_Simulation_LastTransition_Id, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Simulation_LastTransition_Number = new ExpandedNodeId(Oven.Variables.OvenType_Simulation_LastTransition_Number, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Simulation_LastTransition_TransitionTime = new ExpandedNodeId(Oven.Variables.OvenType_Simulation_LastTransition_TransitionTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Simulation_Deletable = new ExpandedNodeId(Oven.Variables.OvenType_Simulation_Deletable, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Simulation_AutoDelete = new ExpandedNodeId(Oven.Variables.OvenType_Simulation_AutoDelete, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Simulation_RecycleCount = new ExpandedNodeId(Oven.Variables.OvenType_Simulation_RecycleCount, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Simulation_ProgramDiagnostic_CreateSessionId = new ExpandedNodeId(Oven.Variables.OvenType_Simulation_ProgramDiagnostic_CreateSessionId, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Simulation_ProgramDiagnostic_CreateClientName = new ExpandedNodeId(Oven.Variables.OvenType_Simulation_ProgramDiagnostic_CreateClientName, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Simulation_ProgramDiagnostic_InvocationCreationTime = new ExpandedNodeId(Oven.Variables.OvenType_Simulation_ProgramDiagnostic_InvocationCreationTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Simulation_ProgramDiagnostic_LastTransitionTime = new ExpandedNodeId(Oven.Variables.OvenType_Simulation_ProgramDiagnostic_LastTransitionTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Simulation_ProgramDiagnostic_LastMethodCall = new ExpandedNodeId(Oven.Variables.OvenType_Simulation_ProgramDiagnostic_LastMethodCall, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Simulation_ProgramDiagnostic_LastMethodSessionId = new ExpandedNodeId(Oven.Variables.OvenType_Simulation_ProgramDiagnostic_LastMethodSessionId, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Simulation_ProgramDiagnostic_LastMethodInputArguments = new ExpandedNodeId(Oven.Variables.OvenType_Simulation_ProgramDiagnostic_LastMethodInputArguments, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Simulation_ProgramDiagnostic_LastMethodOutputArguments = new ExpandedNodeId(Oven.Variables.OvenType_Simulation_ProgramDiagnostic_LastMethodOutputArguments, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Simulation_ProgramDiagnostic_LastMethodInputValues = new ExpandedNodeId(Oven.Variables.OvenType_Simulation_ProgramDiagnostic_LastMethodInputValues, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Simulation_ProgramDiagnostic_LastMethodOutputValues = new ExpandedNodeId(Oven.Variables.OvenType_Simulation_ProgramDiagnostic_LastMethodOutputValues, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Simulation_ProgramDiagnostic_LastMethodCallTime = new ExpandedNodeId(Oven.Variables.OvenType_Simulation_ProgramDiagnostic_LastMethodCallTime, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Simulation_ProgramDiagnostic_LastMethodReturnStatus = new ExpandedNodeId(Oven.Variables.OvenType_Simulation_ProgramDiagnostic_LastMethodReturnStatus, Oven.Namespaces.Oven);

        /// <remarks />
        public static readonly ExpandedNodeId OvenType_Simulation_UpdateRate = new ExpandedNodeId(Oven.Variables.OvenType_Simulation_UpdateRate, Oven.Namespaces.Oven);
    }
    #endregion

    #region BrowseName Declarations
    /// <remarks />
    [System.CodeDom.Compiler.GeneratedCodeAttribute("Opc.Ua.ModelCompiler", "1.0.0.0")]
    public static partial class BrowseNames
    {
        /// <remarks />
        public const string Alarm = "alarm";

        /// <remarks />
        public const string AlarmData = "alarmData";

        /// <remarks />
        public const string Baking = "Baking";

        /// <remarks />
        public const string BakingStateMachineType = "BakingStateMachineType";

        /// <remarks />
        public const string bufPlat1State = "bufPlat1State";

        /// <remarks />
        public const string bufPlat2State = "bufPlat2State";

        /// <remarks />
        public const string bufPlat3State = "bufPlat3State";

        /// <remarks />
        public const string bufPlat4State = "bufPlat4State";

        /// <remarks />
        public const string bufPlat5State = "bufPlat5State";

        /// <remarks />
        public const string Cavity1 = "Cavity#1";

        /// <remarks />
        public const string Cavity2 = "Cavity#2";

        /// <remarks />
        public const string Cavity3 = "Cavity#3";

        /// <remarks />
        public const string Cavity4 = "Cavity#4";

        /// <remarks />
        public const string Cavity5 = "Cavity#5";

        /// <remarks />
        public const string CavityAlarmDataType = "CavityAlarmDataType";

        /// <remarks />
        public const string CavityAlarmType = "CavityAlarmType";

        /// <remarks />
        public const string CavityDataType = "CavityDataType";

        /// <remarks />
        public const string CavityParamType = "CavityParamType";

        /// <remarks />
        public const string CavityStateType = "CavityStateType";

        /// <remarks />
        public const string CavityType = "CavityType";

        /// <remarks />
        public const string currentTemp = "currentTemp";

        /// <remarks />
        public const string cycleBlowPressure = "cycleBlowPressure";

        /// <remarks />
        public const string cycleBlowTime = "cycleBlowTime";

        /// <remarks />
        public const string cycleHoldTime = "cycleHoldTime";

        /// <remarks />
        public const string cycleInterval = "cycleInterval";

        /// <remarks />
        public const string cycleTimes = "cycleTimes";

        /// <remarks />
        public const string Data = "data";

        /// <remarks />
        public const string doorAlarm = "doorAlarm";

        /// <remarks />
        public const string doorState = "doorState";

        /// <remarks />
        public const string dwellState = "dwellState";

        /// <remarks />
        public const string fingerAlarm = "fingerAlarm";

        /// <remarks />
        public const string fingerCommAlarm = "fingerCommAlarm";

        /// <remarks />
        public const string Halt = "Halt";

        /// <remarks />
        public const string leftMechTempAlarm = "leftMechTempAlarm";

        /// <remarks />
        public const string leftPlateDetectAlarm = "leftPlateDetectAlarm";

        /// <remarks />
        public const string leftTempAlarm = "leftTempAlarm";

        /// <remarks />
        public const string maxTemp = "maxTemp";

        /// <remarks />
        public const string minTemp = "minTemp";

        /// <remarks />
        public const string OffloadAlarmType = "OffloadAlarmType";

        /// <remarks />
        public const string OffloadStateType = "OffloadStateType";

        /// <remarks />
        public const string OffloadType = "OffloadType";

        /// <remarks />
        public const string OnloadAlarmType = "OnloadAlarmType";

        /// <remarks />
        public const string OnloadStateType = "OnloadStateType";

        /// <remarks />
        public const string OnloadType = "OnloadType";

        /// <remarks />
        public const string OvenType = "OvenType";

        /// <remarks />
        public const string Params = "params";

        /// <remarks />
        public const string patrolTemp = "patrolTemp";

        /// <remarks />
        public const string plat1Alarm = "plat1Alarm";

        /// <remarks />
        public const string plat1PlateBatNum = "plat1PlateBatNum";

        /// <remarks />
        public const string plat1PlateState = "plat1PlateState";

        /// <remarks />
        public const string plat2Alarm = "plat2Alarm";

        /// <remarks />
        public const string plat2PlateBatNum = "plat2PlateBatNum";

        /// <remarks />
        public const string plat2PlateState = "plat2PlateState";

        /// <remarks />
        public const string plat3PlateBatNum = "plat3PlateBatNum";

        /// <remarks />
        public const string plat3PlateState = "plat3PlateState";

        /// <remarks />
        public const string plateHeaterState = "plateHeaterState";

        /// <remarks />
        public const string plateScannerAlarm = "plateScannerAlarm";

        /// <remarks />
        public const string preheatBlowPressure = "preheatBlowPressure";

        /// <remarks />
        public const string preheatPumpTime = "preheatPumpTime";

        /// <remarks />
        public const string preheatTime = "preheatTime";

        /// <remarks />
        public const string Reset = "Reset";

        /// <remarks />
        public const string Resume = "Resume";

        /// <remarks />
        public const string rightMechTempAlarm = "rightMechTempAlarm";

        /// <remarks />
        public const string rightPlateDetectAlarm = "rightPlateDetectAlarm";

        /// <remarks />
        public const string rightTempAlarm = "rightTempAlarm";

        /// <remarks />
        public const string robotAlarm = "robotAlarm";

        /// <remarks />
        public const string robotCommAlarm = "robotCommAlarm";

        /// <remarks />
        public const string robotSafeState = "robotSafeState";

        /// <remarks />
        public const string runningTime = "runningTime";

        /// <remarks />
        public const string scanner1Alarm = "scanner1Alarm";

        /// <remarks />
        public const string scanner2Alarm = "scanner2Alarm";

        /// <remarks />
        public const string setTemp = "setTemp";

        /// <remarks />
        public const string Simulation = "Simulation";

        /// <remarks />
        public const string Start = "Start";

        /// <remarks />
        public const string state = "state";

        /// <remarks />
        public const string State = "state";

        /// <remarks />
        public const string Suspend = "Suspend";

        /// <remarks />
        public const string TransferAlarmType = "TransferAlarmType";

        /// <remarks />
        public const string TransferStateType = "TransferStateType";

        /// <remarks />
        public const string TransferType = "TransferType";

        /// <remarks />
        public const string UpdateRate = "UpdateRate";

        /// <remarks />
        public const string vacuum = "vacuum";

        /// <remarks />
        public const string vacuumA = "vacuumA";

        /// <remarks />
        public const string vacuumAlarm = "vacuumAlarm";

        /// <remarks />
        public const string vacuumAlarmValue = "vacuumAlarmValue";

        /// <remarks />
        public const string vacuumB = "vacuumB";

        /// <remarks />
        public const string vacuumBreakerAlarm = "vacuumBreakerAlarm";

        /// <remarks />
        public const string vacuumBreakerPressure = "vacuumBreakerPressure";

        /// <remarks />
        public const string vacuumBreakerState = "vacuumBreakerState";

        /// <remarks />
        public const string vacuumBreakerTime = "vacuumBreakerTime";

        /// <remarks />
        public const string vacuumGauge1Alarm = "vacuumGauge1Alarm";

        /// <remarks />
        public const string vacuumHoldTime = "vacuumHoldTime";

        /// <remarks />
        public const string vacuumPumpTimeA = "vacuumPumpTimeA";

        /// <remarks />
        public const string vacuumPumpTimeB = "vacuumPumpTimeB";
    }
    #endregion

    #region Namespace Declarations
    /// <remarks />
    [System.CodeDom.Compiler.GeneratedCodeAttribute("Opc.Ua.ModelCompiler", "1.0.0.0")]
    public static partial class Namespaces
    {
        /// <summary>
        /// The URI for the OpcUa namespace (.NET code namespace is 'Opc.Ua').
        /// </summary>
        public const string OpcUa = "http://opcfoundation.org/UA/";

        /// <summary>
        /// The URI for the OpcUaXsd namespace (.NET code namespace is 'Opc.Ua').
        /// </summary>
        public const string OpcUaXsd = "http://opcfoundation.org/UA/2008/02/Types.xsd";

        /// <summary>
        /// The URI for the Oven namespace (.NET code namespace is 'Oven').
        /// </summary>
        public const string Oven = "http://opc-ua.org/UA/Oven/";
    }
    #endregion
}