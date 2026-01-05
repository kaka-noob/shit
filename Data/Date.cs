using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Intrinsics.Arm;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace PublicDate
{
    //报文ID
    public enum MessagesId
    {
        CM_GEN001_CTL_SystemStatus = 0x001,
        CM_GEN003_MNT_ErrorCode = 0x003,
        CM_GEN004_CTL_SystemLocked = 0x004,
        CM_GEN005_CTL_BikeAlarm = 0x005,
        CM_MC010_MNT_RideStatus = 0x010,
        CM_MC011_MNT_BatteryStatus = 0x011,
        CM_MC012_MNT_PowerStatus = 0x012,
        CM_MC013_MNT_DistanceInfo = 0x013,
        CM_MC014_MNT_SpeedInfo = 0x014,
        CM_MC015_MNT_BikeStatus = 0x015,
        CM_MC016_MNT_EnergyConspt = 0x016,
        CM_MC017_CFG_BikeConfig = 0x017,
        CM_MC018_CFG_HmiConfig = 0x018,
        CM_HMI020_CTL_RideControl = 0x020,
        CM_BMS030_MNT_BatteryStatus1 = 0x030,
        CM_BMS031_MNT_BatteryStatus2 = 0x031,
        CM_BMS032_MNT_ProtectStatus = 0x032,
        CM_BMS033_MNT_ChargeControl = 0x033,
        CM_BMS034_MNT_BatteryConfig = 0x034,
        CM_OBC0E0_MNT_ChargeStatus = 0x0E0,
        GEN_CTL_DiagSessionControl = 0x100,
        GEN_CTL_CommunicationControl = 0x101,
        GEN_CTL_TesterPresent = 0x102,
        GEN_CTL_ECUReset = 0x103,
        GEN_CTL_SecurityAccess = 0x104,
        GEN_CTL_DownloadCmd = 0x110,
        GEN_CTL_UploadCmd = 0x111,
        GEN_CTL_FirmwareTransmission = 0x112,
        GEN_CTL_SecuredDataTransmission = 0x113,
        GEN_MNT_EcuState = 0x120,
        GEN_INF_SoftwareVersion = 0x121,
        GEN_INF_BootloaderVersion = 0x122,
        GEN_INF_ProtocolVersion = 0x123,
        GEN_CFG_HardwareVersion = 0x124,
        GEN_CFG_PcbaSerialNumber = 0x125,
        GEN_CFG_ProcuctSerialNumber = 0x126,
        GEN_CFG_ProductModel = 0x12B,
        // 3. BMS Model
        BMS_MNT_BMSModel = 0x339,

        // 4. Cell Model
        BMS_MNT_CellModel = 0x340,

        // 8. Manufacturer
        GEN_CFG_Manufacturer = 0x129,

        // 9. Number of Cells in Series
        BMS_MNT_CellsInSeries = 0x336,

        // 10. Number of Cells in Parallel
        BMS_MNT_CellsInParallel = 0x337,

        // 11. Design Capacity
        BMS_MNT_DesignCapacity_mAH = 0x307,

        // 12. Design Voltage
        BMS_CFG_NominalVoltage_V = 0x303,

        // 13. Clock Date / Time
        BMS_MNT_RealTimeClock = 0x338,

        // 15. Health Degree
        BMS_MNT_BatteryHealthDegree = 0x301,

        // 16. SOC
        BMS_MNT_BatterySoc_Pct = 0x308,

        // 17. Battery Voltage
        BMS_MNT_BatteryVoltage_V = 0x302,

        // 18. Remaining Capacity
        BMS_MNT_LeftCapacity_mAH = 0x305,

        // 19. Full Charge Capacity
        BMS_MNT_FullCapacity_mAH = 0x306,

        // 20. Current
        BMS_MNT_BatteryCurrent_A = 0x304,

        // 21. Number of Cycles
        BMS_MNT_BatteryCycleCount = 0x309,

        // 22. Time since last charge
        BMS_MNT_LastChargeTimeInterv_H = 0x310,

        // 23. Maximum Cell temperature
        BMS_MNT_BatteryMaxCellTemp_C = 0x314,

        // 24. Minimum Cell temperature
        BMS_MNT_BatteryMinCellTemp_C = 0x315,

        // 25. Cell Temp 1
        BMS_MNT_CellTemp1_C = 0x333,

        // 26. Cell Temp 2
        BMS_MNT_CellTemp2_C = 0x334,

        // 27. Cell Temp 3
        BMS_MNT_CellTemp3_C = 0x335,

        // 28. Charge MOS Temperature
        BMS_MNT_ChargeMosTemp_C = 0x316,

        // 29. Discharge MOS Temperature
        BMS_MNT_DischargeMosTemp_C = 0x317,

        // 30. Charge MOS Status
        BMS_MNT_ChargeMosStatus = 0x322,

        // 31. Discharge MOS Status
        BMS_MNT_DischargeMosStatus = 0x323,

        // 32. Charge Status
        BMS_MNT_BatteryStatus = 0x300,

        // 33. Charger connection status
        BMS_MNT_ChargerConnection = 0x324,

        // 50. Maximum continuous discharge current
        BMS_MNT_MaxContinusDischargeCurrent_A = 0x311,

        // 51. Maximum battery charging current
        BMS_MNT_MaxChargeCurrent_A = 0x312,

        // 52. Cell low voltage protection
        BMS_MNT_CellLowVoltageProtect_mV = 0x325,

        // 53. Charge over temperature protection
        BMS_MNT_ChargeOverTempProtect_C = 0x318,

        // 54. Charge low temperature protection
        BMS_MNT_ChargeLowTempProtect_C = 0x319,

        // 55. Discharge over temperature protection
        BMS_MNT_DischargeOverTempProtect_C = 0x320,

        // 56. Discharge low temperature protection
        BMS_MNT_DischargeLowTempProtect_C = 0x321,

        // 57. BMS Log
        BMS_MNT_Log = 0x341,
        BMS_MNT_CellVoltage_1_4_mV = 0x326,
        BMS_MNT_CellVoltage_5_8_mV = 0x327,
        BMS_MNT_CellVoltage_9_12_mV = 0x328,
        BMS_MNT_CellVoltage_13_16_mV = 0x329,
        BMS_MNT_BatteryMaxCellVoltage_V = 0x330,
        BMS_MNT_BatteryMinCellVoltage_V = 0x331,
        BMS_MNT_MaxCellDifferVoltage_V = 0x332,

        GEN_CFG_OrderNumber = 0x127,
        GEN_CFG_Customer = 0x128,
        GEN_CFG_Manufacture = 0x129,
        GEN_CFG_ManufactureDate = 0x12A,
        GEN_CFG_DiagnosticModel = 0x12B,
        GEN_MNT_ReadDTCNum = 0x12C,
        GEN_MNT_ReadPresentDTCList = 0x12D,
        GEN_MNT_ReadHistoryDTCList = 0x12E,
        GEN_MNT_ReadDTCSnapShoot = 0x12F,
        GEN_MNT_ClearDiagInformation = 0x130,
        GEN_INF_ProtocolVersionMemo = 0x131,
        GEN_MNT_NVMStatus = 0x13A,
        GEN_Cfg_SetNvmLogicFormat = 0x13B,
        GEN_CTL_NVMSetPhysicalFormat = 0x13C,
        GEN_Cfg_SetNvmDefault = 0x13D,
        MC_INF_BikeNumber = 0x140,
        MC_INF_FrameNumber = 0x141,
        MC_CFG_RegistedNodes = 0x150,
        MC_CFG_MotorType = 0x151,
        MC_CFG_PedalSensorType = 0x152,
        MC_CFG_WheelPerimeterReal_MM = 0x153,
        MC_CFG_WheelPerimeterBase_MM = 0x154,
        MC_CFG_WheelPerimeterCfgMin_MM = 0x155,
        MC_CFG_WheelPerimeterCfgMax_MM = 0x156,
        MC_CFG_MaxAssistSpeedLimit_KMH = 0x157,
        MC_CFG_SetBikeODO_KM = 0x158,
        MC_CFG_SetBikeHideODO_KM = 0x159,
        MC_CFG_TripReset = 0x15A,
        MC_CFG_TripWorkMode = 0x15B,
        MC_CFG_RangeBaseData_WHpKM = 0x15C,
        MC_CFG_MaxHumanPower_W = 0x15D,
        MC_CFG_NextServiceODO_KM = 0x15E,
        MC_CFG_NextServiceDate = 0x15F,
        MC_CFG_BikeLockedFlag = 0x160,
        MC_MNT_BikeODO_KM = 0x161,
        MC_MNT_BikeHideODO_KM = 0x162,
        MC_MNT_Trip_KM = 0x163,
        MC_MNT_ODOTime_S = 0x164,
        MC_MNT_TripTime_S = 0x165,
        MC_MNT_TripAverageSpeed_KMH = 0x166,
        MC_MNT_TripMaxSpeed_KMH = 0x167,
        MC_MNT_BikeRange_KM = 0x168,
        MC_MNT_HumanPowerRt_W = 0x169,
        MC_MNT_MotorPowerRt_W = 0x16A,
        MC_MNT_BikeServiceRequired = 0x16B,
        MC_MNT_EnergyConspt_kcal = 0x16C,
        MC_CFG_WheelSizeConfigable = 0x170,
        MC_CFG_SpeedLimitConfigable = 0x171,
        MC_CFG_HmiUnitType = 0x172,
        MC_CFG_HmiLanguage = 0x173,
        MC_CFG_BatteryVoltageType = 0x17A,
        MC_CFG_SetBatteryCapacity_MAH = 0x17B,
        MC_CFG_DcCurrentLimit_A = 0x17C,
        MC_CFG_DcCurrentKp = 0x17D,
        MC_CFG_DcCurrentKi = 0x17E,
        MC_MNT_BatteryVoltage_V = 0x180,
        MC_MNT_BatteryCurrent_A = 0x181,
        MC_MNT_BatterySoc_PCT = 0x182,
        MC_MNT_BatteryLow = 0x183,
        MC_MNT_PCB5VPower_mV = 0x184,
        MC_MNT_PCB6VPower_mV = 0x185,
        MC_CFG_ThrottleAvriable = 0x188,
        MC_CFG_ThrottleDeviceType = 0x189,
        MC_CFG_ThrottleAssistSpeedLimit_KMH = 0x18A,
        MC_CFG_ThrottleVoltageMin_MV = 0x18B,
        MC_CFG_ThrottleVoltageMax_MV = 0x18C,
        MC_CFG_ThrottleVoltageActived_MV = 0x18D,
        MC_CFG_ThrottleVoltageInactived_MV = 0x18E,
        MC_CFG_ThrottleActiveTime_S = 0x18F,
        MC_MNT_ThrottleState = 0x190,
        MC_MNT_ThrottleVoltage_MV = 0x191,
        MC_MNT_ThrottleOut_PCT = 0x192,
        MC_MNT_ThrottleError = 0x193,
        MC_CFG_TorqSensVoltMin_MV = 0x198,
        MC_CFG_TorqSensVoltMax_MV = 0x199,
        MC_CFG_TorqSensSensitivity_MVpNM = 0x19A,
        MC_MNT_TorqSensState = 0x19B,
        MC_MNT_TorqSensVoltage_MV = 0x19C,
        MC_MNT_TorqSensVoltageZero_MV = 0x19D,
        MC_MNT_TorqueValue_NM = 0x19E,
        MC_CFG_CadSensPulseInCycle = 0x19F,
        MC_CFG_CadSensDuty_PCT = 0x200,
        MC_MNT_CadSensDirInput = 0x202,
        MC_MNT_CadSensInput = 0x203,
        MC_MNT_CadSensPulseCount = 0x204,
        MC_MNT_CadSensValue_RPM = 0x205,
        MC_MNT_CadSensDirection = 0x206,
        MC_MNT_CadSensError = 0x207,
        MC_CFG_SpdSensPulseInCycle = 0x210,
        MC_CFG_SpeedAdjustFactor = 0x211,
        MC_MNT_SpdSensInput = 0x212,
        MC_MNT_SpdSensPulseCount = 0x213,
        MC_MNT_WheelSpeed_RPM = 0x214,
        MC_MNT_BikeSpeed_KMH = 0x215,
        MC_MNT_SpdSensError = 0x216,
        MC_MNT_BrakeSensorInput = 0x217,
        MC_MNT_BrakeSensorStatus = 0x218,
        MC_MNT_BrakeSensorError = 0x219,
        MC_CFG_GearSensorAvriable = 0x21C,
        MC_CFG_GearSensorActiveTime_MS = 0x21D,
        MC_CFG_GearSensorDrive_PCT = 0x21E,
        MC_MNT_GearSensorInput = 0x21F,
        MC_MNT_GearSensorStatus = 0x220,
        MC_MNT_GearSensorError = 0x221,
        MC_CFG_LightOperateAvriable = 0x224,
        MC_CFG_LightWorkMode = 0x225,
        MC_CFG_SetFrontLightPwm_PCT = 0x226,
        MC_CFG_BrakeLightAvriable = 0x227,
        MC_CFG_SetBrakeLowLightPwm_PCT = 0x228,
        MC_CFG_SetBrakeHighLightPwm_PCT = 0x229,
        MC_CTL_FrontLightOn = 0x22A,
        MC_CTL_RearLightOn = 0x22B,
        MC_CTL_LightAuto = 0x22C,
        MC_CTL_BrakeLightOn = 0x22D,
        MC_MNT_FrontLightError = 0x22E,
        MC_MNT_RearLightError = 0x22F,
        MC_CFG_MotorLd_H = 0x230,
        MC_CFG_MotorLq_H = 0x231,
        MC_CFG_MotorRs_OHM = 0x232,
        MC_CFG_MotorFlux_VpHZ = 0x233,
        MC_CFG_MotorPoles = 0x234,
        MC_CFG_MotorIqKp = 0x235,
        MC_CFG_MotorIqKi = 0x236,
        MC_CFG_MotorIdKp = 0x237,
        MC_CFG_MotorIdKi = 0x238,
        MC_CFG_MotorSpeedKp = 0x239,
        MC_CFG_MotorSpeedKi = 0x23A,
        MC_CFG_MotorOvmEnable = 0x23B,
        MC_CFG_MotorFwcEnable = 0x23C,
        MC_CFG_MotorMtpaEnable = 0x23D,
        MC_CFG_RsOnlineEnable = 0x23E,
        MC_CFG_MotorAngleSensorType = 0x23F,
        MC_CFG_MotorHallAngleCW = 0x240,
        MC_CFG_MotorHallAngleCCW = 0x241,
        MC_CFG_MaxPhaseCurrent_A = 0x242,
        MC_CFG_MotorMaxTorqueRiseRate_NMpS = 0x243,
        MC_CFG_MotorSpinDirection = 0x244,
        MC_CFG_MotorRatedPower_W = 0x245,
        MC_CFG_MotorGearRatio = 0x246,
        MC_CTL_MotorControlByDiag = 0x247,
        MC_CTL_MotorIdentyEnable = 0x248,
        MC_CTL_MotorEnabled = 0x249,
        MC_CTL_MotorDriveMode = 0x24A,
        MC_CTL_MotorPhaseCurrentRef_A = 0x24B,
        MC_CTL_MotorSpeedRef_RPM = 0x24C,
        MC_CTL_MotorSpeedRiseRateRef_RPMpS = 0x24D,
        MC_CTL_HallAngleCalibrationEnable = 0x24E,
        MC_MNT_HallAngleCalibratResult = 0x24F,
        MC_MNT_MotorSpeed_RPM = 0x250,
        MC_MNT_SingalMotorSpeed_RPM = 0x251,
        MC_MNT_MotorPhaseCurrent_A = 0x252,
        MC_MNT_MotorTorque_NM = 0x253,
        MC_MNT_MotorState = 0x254,
        MC_MNT_MotorEstState = 0x255,
        MC_MNT_RsOnline_OHM = 0x256,
        MC_MNT_MotorHallState = 0x257,
        MC_CTL_EncoderCalibrateEnable = 0x258,
        MC_CTL_EncoderSinCosUpdateEnable = 0x259,
        MC_CTL_EncoderAE_UpdateEnable = 0x25A,
        MC_MNT_EncoderCalibrateResult = 0x25B,
        MC_MNT_EncoderCalibratePhase = 0x25C,
        MC_MNT_EncoderAnglephaseAE = 0x25D,
        MC_MNT_EncoderSinSourceMAX = 0x25E,
        MC_MNT_EncoderSinSourceMIN = 0x25F,
        MC_MNT_EncoderSinSourceOffset = 0x260,
        MC_MNT_EncoderSinSourceRange = 0x261,
        MC_MNT_EncoderCosSourceMAX = 0x263,
        MC_MNT_EncoderCosSourceMIN = 0x264,
        MC_MNT_EncoderCosSourceOffset = 0x265,
        MC_MNT_EncoderCosSourceRange = 0x266,
        MC_MNT_EncoderCDS_MAX = 0x268,
        MC_MNT_EncoderCDS_MIN = 0x269,
        MC_MNT_EncoderCDS_Offset = 0x26A,
        MC_MNT_EncoderCDS_Range = 0x26B,
        MC_MNT_EncoderCPS_MAX = 0x26C,
        MC_MNT_EncoderCPS_MIN = 0x26D,
        MC_MNT_EncoderCPS_Offset = 0x26E,
        MC_MNT_EncoderCPS_Range = 0x26F,
        MC_CFG_AssistAlgorithmType = 0x270,
        MC_CFG_AstLvl_AssistRatio_PCT = 0x271,

        MC_CFG_AstLvl_AssistTorque_PCT = 0x272,
        MC_CFG_AstLvl_AssistDCCurrent_PCT = 0x273,
        MC_CFG_AstLvl_AssistSpeed_PCT = 0x274,
        MC_CFG_AstLvl_AssistResponse_PCT = 0x275,
        MC_CFG_Assist_StartupCadenceAngle = 0x276,
        MC_CFG_Assist_StartupCadence_RPM = 0x277,
        MC_CFG_Assist_StartupTorque_NM = 0x278,
        MC_CFG_Smart_ComfortTorqueMin_NM = 0x279,
        MC_CFG_Smart_ComfortTorqueMax_NM = 0x27A,
        MC_CFG_SpeedLimitOffsetDecrease_KMH = 0x27B,
        MC_CFG_SpeedLimitOffsetStop_KMH = 0x27C,
        MC_CFG_MaxAlgorithmTorque_NM = 0x27D,
        MC_CFG_SoftStartEnable = 0x27E,
        MC_CFG_AssistLevel = 0x27F,
        MC_CFG_SmartAssist = 0x280,
        MC_MNT_AssistRatioRt = 0x281,
        MC_MNT_SpeedLimitFactor_PCT = 0x282,
        MC_CFG_SmartAvriable = 0x283,
        MC_CFG_ThrottleAlgorithmType = 0x28A,
        MC_CFG_ThrottleInactiveSpeed_KMH = 0x28B,
        MC_CFG_ThrottleActiveSpeed_KMH = 0x28C,
        MC_CFG_WalkAvriable = 0x290,
        MC_CFG_WalkSpeed_KMH = 0x291,
        MC_CFG_WalkPower_W = 0x292,
        MC_CTL_WalkControl = 0x293,
        MC_CFG_ControllerTempLimitEnable = 0x298,
        MC_CFG_MCHighTempWarnValue_C = 0x299,
        MC_CFG_MCHighTempErrorValue_C = 0x29A,
        MC_MNT_MCTempMaxMemorized_C = 0x29B,
        MC_MNT_MCTempValue_C = 0x29C,
        MC_MNT_ControllerTempLimitFactor_PCT = 0x29D,
        MC_CFG_MotorTempLimitEnable = 0x29E,
        MC_CFG_MotorHighTempWarnValue_C = 0x29F,
        MC_CFG_MotorHighTempErrorValue_C = 0x2A0,
        MC_MNT_MotorTempMaxMemorized_C = 0x2A1,
        MC_MNT_MotorTempValue_C = 0x2A3,
        MC_MNT_MotorTempLimitFactor_PCT = 0x2A2,
        MC_CFG_MotorStallProtectEnable = 0x2A4,
        MC_MNT_MotorStallLimitFactor_PCT = 0x2A5,
        MC_CFG_LowBatDecreaseAssist_mAH = 0x2A6,
        MC_CFG_LowBatStopAssist_mAH = 0x2A7,
        MC_MNT_MotorLowBatLimitFactor_PCT = 0x2A8,
        MC_CFG_PhaseUnbalanceProtectEnable = 0x2A9,
        MC_CFG_LossPhaseProtectEnable = 0x2AA,
        MC_MNT_MotorProtectionFactor_PCT = 0x2AB,
        ENGR_CTL_SetDigitIO = 0x780,
        ENGR_MNT_ReadDigitIO = 0x781,
        ENGR_CTL_SetPWM = 0x782,
        ENGR_MNT_ReadAD = 0x783,
        ENGR_MNT_ReadCap = 0x784,
        ENGR_MNT_ReadTimer = 0x785,
        ENGR_MNT_WriteMemoryByAddr = 0x786,
        ENGR_MNT_ReadMemoryByAddr = 0x787,
        ENGR_CTL_TestCommand = 0x790,
        ENGR_MNT_Monitor0_1 = 0x791,
        ENGR_MNT_Monitor2_3 = 0x792,
        ENGR_MNT_Monitor4_5 = 0x793,
        ENGR_MNT_Monitor6_7 = 0x794,
        ENGR_MNT_Monitor8_9 = 0x795,
        ENGR_MNT_Monitor10_11 = 0x796,
        ENGR_MNT_Monitor12_13 = 0x797,
        ENGR_MNT_Monitor14_15 = 0x798,
        ENGR_MNT_MonitorName0 = 0x7B0,
        ENGR_MNT_MonitorName1 = 0x7B1,
        ENGR_MNT_MonitorName2 = 0x7B2,
        ENGR_MNT_MonitorName3 = 0x7B3,
        ENGR_MNT_MonitorName4 = 0x7B4,
        ENGR_MNT_MonitorName5 = 0x7B5,
        ENGR_MNT_MonitorName6 = 0x7B6,
        ENGR_MNT_MonitorName7 = 0x7B7,
        ENGR_MNT_MonitorName8 = 0x7B8,
        ENGR_MNT_MonitorName9 = 0x7B9,
        ENGR_MNT_MonitorName10 = 0x7BA,
        ENGR_MNT_MonitorName11 = 0x7BB,
        ENGR_MNT_MonitorName12 = 0x7BC,
        ENGR_MNT_MonitorName13 = 0x7BD,
        ENGR_MNT_MonitorName14 = 0x7BE,
        ENGR_MNT_MonitorName15 = 0x7BF,
        MFG_MNT_SensorParam = 0x7A0,
        MFG_MNT_TempParam = 0x7A1,
        MFG_MNT_MotorParam = 0x7A2,
        MFG_CTL_MotorControl = 0x7A3,
        DBX_CTL_SystemPowerControl = 0x740,
        DBX_CTL_CANTerminalResistSel = 0x741,
        DBX_CTL_SetWakeUp = 0x742,
        DBX_MNT_SystemVoltage_V = 0x743,
        DBX_CTL_CommModeControl = 0x744

    }


    //报文的属性
    public class DataInfo : INotifyPropertyChanged
    {
        private bool _isReadSelected = true;
        public bool IsReadSelected
        {
            get { return _isReadSelected; }
            set
            {
                _isReadSelected = value;
                OnPropertyChanged(nameof(IsReadSelected));
            }
        }

        private bool _isWriteSelected = true;
        public bool IsWriteSelected
        {
            get { return _isWriteSelected; }
            set
            {
                _isWriteSelected = value;
                OnPropertyChanged(nameof(IsWriteSelected));
            }
        }

        private bool _isWriteSuccess = false;  // 默认复选框可用
        public bool IsWriteSuccess
        {
            get { return _isWriteSuccess; }
            set
            {
                _isWriteSuccess = value;
                OnPropertyChanged(nameof(IsWriteSuccess));
            }
        }
        private bool _isReadSuccess = false;  // 默认复选框可用
        public bool IsReadSuccess
        {
            get { return _isReadSuccess; }
            set
            {
                _isReadSuccess = value;
                OnPropertyChanged(nameof(IsReadSuccess));
            }
        }
        public string MSGName { get; set; }
        public string MSGID { get; set; }
        public string? DataType { get; set; }
        public string ByteLen { get; set; }
        public string Offset { get; set; }
        public string Factor { get; set; }
        public string Min { get; set; }
        public string Max { get; set; }
        public string? Unit { get; set; }
        public string? AccessType { get; set; }
        public string Data { get; set; }

        // 添加一个 MessagesId 类型的属性
        public MessagesId MessageIdEnum { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

    }
    //给属性赋值
    public class DataInfoAssignment
    {
        // 创建字典来存储 ID 和 DataInfo 的映射
        public static readonly Dictionary<MessagesId, DataInfo> dataInfoList = new Dictionary<MessagesId, DataInfo>
        {													
         /* 0 */	{ MessagesId.CM_GEN001_CTL_SystemStatus,        new DataInfo { MSGName = "CM_GEN001_CTL_SystemStatus",        MSGID = "0x001",      DataType = "hex",     ByteLen = "8",        Offset = "0",     Factor = "0",     Min = "0",        Max = "0",        Unit= string.Empty, AccessType= "RW" }},
        /* 1 */	{ MessagesId.CM_GEN003_MNT_ErrorCode,       new DataInfo { MSGName = "CM_GEN003_MNT_ErrorCode",       MSGID = "0x003",      DataType = "hex",     ByteLen = "8",        Offset = "0",     Factor = "0",     Min = "0",        Max = "0",        Unit= string.Empty, AccessType= "RW" }},
        /* 2 */	{ MessagesId.CM_GEN004_CTL_SystemLocked,        new DataInfo { MSGName = "CM_GEN004_CTL_SystemLocked",        MSGID = "0x004",      DataType = "hex",     ByteLen = "8",        Offset = "0",     Factor = "0",     Min = "0",        Max = "0",        Unit= string.Empty, AccessType= "RW" }},
        /* 3 */	{ MessagesId.CM_GEN005_CTL_BikeAlarm,       new DataInfo { MSGName = "CM_GEN005_CTL_BikeAlarm",       MSGID = "0x005",      DataType = "hex",     ByteLen = "8",        Offset = "0",     Factor = "0",     Min = "0",        Max = "0",        Unit= string.Empty, AccessType= "RW" }},
        /* 4 */	{ MessagesId.CM_MC010_MNT_RideStatus,       new DataInfo { MSGName = "CM_MC010_MNT_RideStatus",       MSGID = "0x010",      DataType = "hex",     ByteLen = "8",        Offset = "0",     Factor = "0",     Min = "0",        Max = "0",        Unit= string.Empty, AccessType= "RW" }},
        /* 5 */	{ MessagesId.CM_MC011_MNT_BatteryStatus,        new DataInfo { MSGName = "CM_MC011_MNT_BatteryStatus",        MSGID = "0x011",      DataType = "hex",     ByteLen = "8",        Offset = "0",     Factor = "0",     Min = "0",        Max = "0",        Unit= string.Empty, AccessType= "RW" }},
        /* 6 */	{ MessagesId.CM_MC012_MNT_PowerStatus,      new DataInfo { MSGName = "CM_MC012_MNT_PowerStatus",      MSGID = "0x012",      DataType = "hex",     ByteLen = "8",        Offset = "0",     Factor = "0",     Min = "0",        Max = "0",        Unit= string.Empty, AccessType= "RW" }},
        /* 7 */	{ MessagesId.CM_MC013_MNT_DistanceInfo,     new DataInfo { MSGName = "CM_MC013_MNT_DistanceInfo",     MSGID = "0x013",      DataType = "hex",     ByteLen = "8",        Offset = "0",     Factor = "0",     Min = "0",        Max = "0",        Unit= string.Empty, AccessType= "RW" }},
        /* 8 */	{ MessagesId.CM_MC014_MNT_SpeedInfo,        new DataInfo { MSGName = "CM_MC014_MNT_SpeedInfo",        MSGID = "0x014",      DataType = "hex",     ByteLen = "8",        Offset = "0",     Factor = "0",     Min = "0",        Max = "0",        Unit= string.Empty, AccessType= "RW" }},
        /* 9 */	{ MessagesId.CM_MC015_MNT_BikeStatus,       new DataInfo { MSGName = "CM_MC015_MNT_BikeStatus",       MSGID = "0x015",      DataType = "hex",     ByteLen = "8",        Offset = "0",     Factor = "0",     Min = "0",        Max = "0",        Unit= string.Empty, AccessType= "RW" }},
        /* 10 */	{ MessagesId.CM_MC016_MNT_EnergyConspt,     new DataInfo { MSGName = "CM_MC016_MNT_EnergyConspt",     MSGID = "0x016",      DataType = "hex",     ByteLen = "8",        Offset = "0",     Factor = "0",     Min = "0",        Max = "0",        Unit= string.Empty, AccessType= "RW" }},
        /* 11 */	{ MessagesId.CM_MC017_CFG_BikeConfig,       new DataInfo { MSGName = "CM_MC017_CFG_BikeConfig",       MSGID = "0x017",      DataType = "hex",     ByteLen = "8",        Offset = "0",     Factor = "0",     Min = "0",        Max = "0",        Unit= string.Empty, AccessType= "RW" }},
        /* 12 */	{ MessagesId.CM_MC018_CFG_HmiConfig,        new DataInfo { MSGName = "CM_MC018_CFG_HmiConfig",        MSGID = "0x018",      DataType = "hex",     ByteLen = "8",        Offset = "0",     Factor = "0",     Min = "0",        Max = "0",        Unit= string.Empty, AccessType= "RW" }},
        /* 13 */	{ MessagesId.CM_HMI020_CTL_RideControl,     new DataInfo { MSGName = "CM_HMI020_CTL_RideControl",     MSGID = "0x020",      DataType = "hex",     ByteLen = "8",        Offset = "0",     Factor = "0",     Min = "0",        Max = "0",        Unit= string.Empty, AccessType= "RW" }},
        /* 14 */	{ MessagesId.CM_BMS030_MNT_BatteryStatus1,      new DataInfo { MSGName = "CM_BMS030_MNT_BatteryStatus1",      MSGID = "0x030",      DataType = "hex",     ByteLen = "8",        Offset = "0",     Factor = "0",     Min = "0",        Max = "0",        Unit= string.Empty, AccessType= "RW" }},
        /* 15 */	{ MessagesId.CM_BMS031_MNT_BatteryStatus2,      new DataInfo { MSGName = "CM_BMS031_MNT_BatteryStatus2",      MSGID = "0x031",      DataType = "hex",     ByteLen = "8",        Offset = "0",     Factor = "0",     Min = "0",        Max = "0",        Unit= string.Empty, AccessType= "RW" }},
        /* 16 */	{ MessagesId.CM_BMS032_MNT_ProtectStatus,       new DataInfo { MSGName = "CM_BMS032_MNT_ProtectStatus",       MSGID = "0x032",      DataType = "hex",     ByteLen = "8",        Offset = "0",     Factor = "0",     Min = "0",        Max = "0",        Unit= string.Empty, AccessType= "RW" }},
        /* 17 */	{ MessagesId.CM_BMS033_MNT_ChargeControl,       new DataInfo { MSGName = "CM_BMS033_MNT_ChargeControl",       MSGID = "0x033",      DataType = "hex",     ByteLen = "8",        Offset = "0",     Factor = "0",     Min = "0",        Max = "0",        Unit= string.Empty, AccessType= "RW" }},
        /* 18 */	{ MessagesId.CM_BMS034_MNT_BatteryConfig,       new DataInfo { MSGName = "CM_BMS034_MNT_BatteryConfig",       MSGID = "0x034",      DataType = "hex",     ByteLen = "8",        Offset = "0",     Factor = "0",     Min = "0",        Max = "0",        Unit= string.Empty, AccessType= "RW" }},
        /* 19 */	{ MessagesId.CM_OBC0E0_MNT_ChargeStatus,        new DataInfo { MSGName = "CM_OBC0E0_MNT_ChargeStatus",        MSGID = "0x0E0",      DataType = "hex",     ByteLen = "8",        Offset = "0",     Factor = "0",     Min = "0",        Max = "0",        Unit= string.Empty, AccessType= "RW" }},
        /* 20 */	{ MessagesId.GEN_CTL_DiagSessionControl,        new DataInfo { MSGName = "GEN_CTL_DiagSessionControl",        MSGID = "0x100",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "2",        Unit= string.Empty, AccessType= "RW" }},
        /* 21 */	{ MessagesId.GEN_CTL_CommunicationControl,      new DataInfo { MSGName = "GEN_CTL_CommunicationControl",      MSGID = "0x101",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RW" }},
        /* 22 */	{ MessagesId.GEN_CTL_TesterPresent,     new DataInfo { MSGName = "GEN_CTL_TesterPresent",     MSGID = "0x102",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "255",      Unit= string.Empty, AccessType= "RW" }},
        /* 23 */	{ MessagesId.GEN_CTL_ECUReset,      new DataInfo { MSGName = "GEN_CTL_ECUReset",      MSGID = "0x103",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RW" }},
        /* 24 */	{ MessagesId.GEN_CTL_SecurityAccess,        new DataInfo { MSGName = "GEN_CTL_SecurityAccess",        MSGID = "0x104",      DataType = "hex",     ByteLen = "8",        Offset = "0",     Factor = "1",     Min = "0",        Max = "0",        Unit= string.Empty, AccessType= "RW" }},
        /* 25 */	{ MessagesId.GEN_CTL_DownloadCmd,       new DataInfo { MSGName = "GEN_CTL_DownloadCmd",       MSGID = "0x110",      DataType = "hex",     ByteLen = "8",        Offset = "0",     Factor = "1",     Min = "0",        Max = "0",        Unit= string.Empty, AccessType= "RW" }},
        /* 26 */	{ MessagesId.GEN_CTL_UploadCmd,     new DataInfo { MSGName = "GEN_CTL_UploadCmd",     MSGID = "0x111",      DataType = "hex",     ByteLen = "8",        Offset = "0",     Factor = "1",     Min = "0",        Max = "0",        Unit= string.Empty, AccessType= "RW" }},
        /* 27 */	{ MessagesId.GEN_CTL_FirmwareTransmission,      new DataInfo { MSGName = "GEN_CTL_FirmwareTransmission",      MSGID = "0x112",      DataType = "hex",     ByteLen = "64~1785",      Offset = "0",     Factor = "1",     Min = "0",        Max = "0",        Unit= string.Empty, AccessType= "RW" }},
        /* 28 */	{ MessagesId.GEN_CTL_SecuredDataTransmission,       new DataInfo { MSGName = "GEN_CTL_SecuredDataTransmission",       MSGID = "0x113",      DataType = "hex",     ByteLen = "64~1785",      Offset = "0",     Factor = "1",     Min = "0",        Max = "0",        Unit= string.Empty, AccessType= "RW" }},
        /* 29 */	{ MessagesId.GEN_MNT_EcuState,      new DataInfo { MSGName = "GEN_MNT_EcuState",      MSGID = "0x120",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "2",        Unit= string.Empty, AccessType= "RO" }},
        /* 30 */	{ MessagesId.GEN_INF_SoftwareVersion,       new DataInfo { MSGName = "GEN_INF_SoftwareVersion",       MSGID = "0x121",      DataType = "uint32",      ByteLen = "4",        Offset = "0",     Factor = "1",     Min = "0",        Max = "0xFFFFFFFF",       Unit= string.Empty, AccessType= "RO" }},
        /* 31 */	{ MessagesId.GEN_INF_BootloaderVersion,     new DataInfo { MSGName = "GEN_INF_BootloaderVersion",     MSGID = "0x122",      DataType = "uint32",      ByteLen = "4",        Offset = "0",     Factor = "1",     Min = "0",        Max = "0xFFFFFFFF",       Unit= string.Empty, AccessType= "RO" }},
        /* 32 */	{ MessagesId.GEN_INF_ProtocolVersion,       new DataInfo { MSGName = "GEN_INF_ProtocolVersion",       MSGID = "0x123",      DataType = "uint32",      ByteLen = "4",        Offset = "0",     Factor = "1",     Min = "0",        Max = "0xFFFFFFFF",       Unit= string.Empty, AccessType= "RO" }},
        /* 33 */	{ MessagesId.GEN_CFG_HardwareVersion,       new DataInfo { MSGName = "GEN_CFG_HardwareVersion",       MSGID = "0x124",      DataType = "hex",     ByteLen = "4",        Offset = "0",     Factor = "1",     Min = "0",        Max = "0",        Unit= string.Empty, AccessType= "RW" }},
        /* 34 */	{ MessagesId.GEN_CFG_PcbaSerialNumber,      new DataInfo { MSGName = "GEN_CFG_PcbaSerialNumber",      MSGID = "0x125",      DataType = "string",      ByteLen = "24",       Offset = "0",     Factor = "1",     Min = "0",        Max = "0",        Unit= string.Empty, AccessType= "RW" }},
        /* 35 */	{ MessagesId.GEN_CFG_ProcuctSerialNumber,       new DataInfo { MSGName = "GEN_CFG_ProcuctSerialNumber",       MSGID = "0x126",      DataType = "string",      ByteLen = "24",       Offset = "0",     Factor = "1",     Min = "0",        Max = "0",        Unit= string.Empty, AccessType= "RW" }},
        /* 36 */	{ MessagesId.GEN_CFG_OrderNumber,       new DataInfo { MSGName = "GEN_CFG_OrderNumber",       MSGID = "0x127",      DataType = "string",      ByteLen = "16",       Offset = "0",     Factor = "0",     Min = "0",        Max = "0",        Unit= string.Empty, AccessType= "RW" }},
        /* 37 */	{ MessagesId.GEN_CFG_Customer,          new DataInfo { MSGName = "GEN_CFG_Customer",      MSGID = "0x128",      DataType = "string",      ByteLen = "16",       Offset = "0",     Factor = "0",     Min = "0",        Max = "0",        Unit= string.Empty, AccessType= "RW" }},
        /* 38 */	{ MessagesId.GEN_CFG_Manufacture,       new DataInfo { MSGName = "GEN_CFG_Manufacture",       MSGID = "0x129",      DataType = "string",      ByteLen = "16",       Offset = "0",     Factor = "1",     Min = "0",        Max = "0",        Unit= string.Empty, AccessType= "RW" }},
        /* 39 */	{ MessagesId.GEN_CFG_ManufactureDate,       new DataInfo { MSGName = "GEN_CFG_ManufactureDate",       MSGID = "0x12A",      DataType = "hex",     ByteLen = "8",        Offset = "0",     Factor = "1",     Min = "0",        Max = "0",        Unit= string.Empty, AccessType= "RW" }},
        /* 40 */	{ MessagesId.GEN_CFG_DiagnosticModel,      new DataInfo { MSGName = "GEN_CFG_DiagnosticModel",      MSGID = "0x12B",      DataType = "string",      ByteLen = "16",       Offset = "0",     Factor = "1",     Min = "0",        Max = "0",        Unit= string.Empty, AccessType= "RW" }},
        /* 41 */	{ MessagesId.GEN_MNT_ReadDTCNum,        new DataInfo { MSGName = "GEN_MNT_ReadDTCNum",        MSGID = "0x12C",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "254",      Unit= string.Empty, AccessType= "RW" }},
        /* 42 */	{ MessagesId.GEN_MNT_ReadPresentDTCList,        new DataInfo { MSGName = "GEN_MNT_ReadPresentDTCList",        MSGID = "0x12D",      DataType = "hex",     ByteLen = "8",        Offset = "0",     Factor = "1",     Min = "0",        Max = "0",        Unit= string.Empty, AccessType= "RW" }},
        /* 43 */	{ MessagesId.GEN_MNT_ReadHistoryDTCList,        new DataInfo { MSGName = "GEN_MNT_ReadHistoryDTCList",        MSGID = "0x12E",      DataType = "hex",     ByteLen = "8",        Offset = "0",     Factor = "1",     Min = "0",        Max = "0",        Unit= string.Empty, AccessType= "RW" }},
        /* 44 */	{ MessagesId.GEN_MNT_ReadDTCSnapShoot,      new DataInfo { MSGName = "GEN_MNT_ReadDTCSnapShoot",      MSGID = "0x12F",      DataType = "hex",     ByteLen = "16",       Offset = "0",     Factor = "1",     Min = "0",        Max = "0",        Unit= string.Empty, AccessType= "RW" }},
        /* 45 */	{ MessagesId.GEN_MNT_ClearDiagInformation,      new DataInfo { MSGName = "GEN_MNT_ClearDiagInformation",      MSGID = "0x130",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RW" }},
        /* 46 */	{ MessagesId.GEN_INF_ProtocolVersionMemo,       new DataInfo { MSGName = "GEN_INF_ProtocolVersionMemo",       MSGID = "0x131",      DataType = "uint32",      ByteLen = "4",        Offset = "0",     Factor = "1",     Min = "0",        Max = "0xFFFFFFFF",       Unit= string.Empty, AccessType= "RO" }},
        /* 47 */	{ MessagesId.GEN_MNT_NVMStatus,     new DataInfo { MSGName = "GEN_MNT_NVMStatus",     MSGID = "0x13A",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "2",        Unit= string.Empty, AccessType= "RO" }},
        /* 48 */	{ MessagesId.GEN_Cfg_SetNvmLogicFormat,     new DataInfo { MSGName = "GEN_Cfg_SetNvmLogicFormat",     MSGID = "0x13B",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RW" }},
        /* 49 */	{ MessagesId.GEN_CTL_NVMSetPhysicalFormat,      new DataInfo { MSGName = "GEN_CTL_NVMSetPhysicalFormat",      MSGID = "0x13C",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RW" }},
        /* 50 */	{ MessagesId.GEN_Cfg_SetNvmDefault,     new DataInfo { MSGName = "GEN_Cfg_SetNvmDefault",     MSGID = "0x13D",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RW" }},
        /* 51 */	{ MessagesId.MC_INF_BikeNumber,     new DataInfo { MSGName = "MC_INF_BikeNumber",     MSGID = "0x140",      DataType = "hex",     ByteLen = "8",        Offset = "0",     Factor = "0",     Min = "0",        Max = "0",        Unit= string.Empty, AccessType= "RW" }},
        /* 52 */	{ MessagesId.MC_INF_FrameNumber,        new DataInfo { MSGName = "MC_INF_FrameNumber",        MSGID = "0x141",      DataType = "hex",     ByteLen = "8",        Offset = "0",     Factor = "0",     Min = "0",        Max = "0",        Unit= string.Empty, AccessType= "RW" }},
        /* 53 */	{ MessagesId.MC_CFG_RegistedNodes,      new DataInfo { MSGName = "MC_CFG_RegistedNodes",      MSGID = "0x150",      DataType = "hex",     ByteLen = "32",       Offset = "0",     Factor = "0",     Min = "0",        Max = "0",        Unit= string.Empty, AccessType= "RW" }},
        /* 54 */	{ MessagesId.MC_CFG_MotorType,      new DataInfo { MSGName = "MC_CFG_MotorType",      MSGID = "0x151",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "2",        Unit= string.Empty, AccessType= "RW" }},
        /* 55 */	{ MessagesId.MC_CFG_PedalSensorType,        new DataInfo { MSGName = "MC_CFG_PedalSensorType",        MSGID = "0x152",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RW" }},
        /* 56 */	{ MessagesId.MC_CFG_WheelPerimeterReal_MM,      new DataInfo { MSGName = "MC_CFG_WheelPerimeterReal_MM",      MSGID = "0x153",      DataType = "uint16",      ByteLen = "2",        Offset = "0",     Factor = "1",     Min = "500",      Max = "3000",     Unit= "mm",       AccessType= "RW" }},
        /* 57 */	{ MessagesId.MC_CFG_WheelPerimeterBase_MM,      new DataInfo { MSGName = "MC_CFG_WheelPerimeterBase_MM",      MSGID = "0x154",      DataType = "uint16",      ByteLen = "2",        Offset = "0",     Factor = "1",     Min = "500",      Max = "3000",     Unit= "mm",       AccessType= "RW" }},
        /* 58 */	{ MessagesId.MC_CFG_WheelPerimeterCfgMin_MM,        new DataInfo { MSGName = "MC_CFG_WheelPerimeterCfgMin_MM",        MSGID = "0x155",      DataType = "uint16",      ByteLen = "2",        Offset = "0",     Factor = "1",     Min = "500",      Max = "3000",     Unit= "mm",       AccessType= "RW" }},
        /* 59 */	{ MessagesId.MC_CFG_WheelPerimeterCfgMax_MM,        new DataInfo { MSGName = "MC_CFG_WheelPerimeterCfgMax_MM",        MSGID = "0x156",      DataType = "uint16",      ByteLen = "2",        Offset = "0",     Factor = "1",     Min = "500",      Max = "3000",     Unit= "mm",       AccessType= "RW" }},
        /* 60 */	{ MessagesId.MC_CFG_MaxAssistSpeedLimit_KMH,        new DataInfo { MSGName = "MC_CFG_MaxAssistSpeedLimit_KMH",        MSGID = "0x157",      DataType = "uint16",      ByteLen = "2",        Offset = "0",     Factor = "0.1",       Min = "5",        Max = "50",       Unit= "KM/H",     AccessType= "RW" }},
        /* 61 */	{ MessagesId.MC_CFG_SetBikeODO_KM,      new DataInfo { MSGName = "MC_CFG_SetBikeODO_KM",      MSGID = "0x158",      DataType = "uint32",      ByteLen = "4",        Offset = "0",     Factor = "0.0001",        Min = "0",        Max = "420000",       Unit= "KM",       AccessType= "RW" }},
        /* 62 */	{ MessagesId.MC_CFG_SetBikeHideODO_KM,      new DataInfo { MSGName = "MC_CFG_SetBikeHideODO_KM",      MSGID = "0x159",      DataType = "uint32",      ByteLen = "4",        Offset = "0",     Factor = "0.0001",        Min = "0",        Max = "420000",       Unit= "KM",       AccessType= "RW" }},
        /* 63 */	{ MessagesId.MC_CFG_TripReset,      new DataInfo { MSGName = "MC_CFG_TripReset",      MSGID = "0x15A",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RW" }},
        /* 64 */	{ MessagesId.MC_CFG_TripWorkMode,       new DataInfo { MSGName = "MC_CFG_TripWorkMode",       MSGID = "0x15B",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RW" }},
        /* 65 */	{ MessagesId.MC_CFG_RangeBaseData_WHpKM,        new DataInfo { MSGName = "MC_CFG_RangeBaseData_WHpKM",        MSGID = "0x15C",      DataType = "hex",     ByteLen = "12",       Offset = "0",     Factor = "0.01",      Min = "2",        Max = "100",      Unit= "WH/KM",        AccessType= "RW" }},
        /* 66 */	{ MessagesId.MC_CFG_MaxHumanPower_W,        new DataInfo { MSGName = "MC_CFG_MaxHumanPower_W",        MSGID = "0x15D",      DataType = "uint16",      ByteLen = "2",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1000",     Unit= "W",        AccessType= "RW" }},
        /* 67 */	{ MessagesId.MC_CFG_NextServiceODO_KM,      new DataInfo { MSGName = "MC_CFG_NextServiceODO_KM",      MSGID = "0x15E",      DataType = "uint32",      ByteLen = "4",        Offset = "0",     Factor = "0.0001",        Min = "0",        Max = "420000",       Unit= "KM",       AccessType= "RW" }},
        /* 68 */	{ MessagesId.MC_CFG_NextServiceDate,        new DataInfo { MSGName = "MC_CFG_NextServiceDate",        MSGID = "0x15F",      DataType = "uint32",      ByteLen = "8",        Offset = "0",     Factor = "1",     Min = "0",        Max = "0",        Unit= "S",        AccessType= "RW" }},
        /* 69 */	{ MessagesId.MC_CFG_BikeLockedFlag,     new DataInfo { MSGName = "MC_CFG_BikeLockedFlag",     MSGID = "0x160",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RW" }},
        /* 70 */	{ MessagesId.MC_MNT_BikeODO_KM,     new DataInfo { MSGName = "MC_MNT_BikeODO_KM",     MSGID = "0x161",      DataType = "uint32",      ByteLen = "4",        Offset = "0",     Factor = "0.0001",        Min = "0",        Max = "420000",       Unit= "KM",       AccessType= "RO" }},
        /* 71 */	{ MessagesId.MC_MNT_BikeHideODO_KM,     new DataInfo { MSGName = "MC_MNT_BikeHideODO_KM",     MSGID = "0x162",      DataType = "uint32",      ByteLen = "4",        Offset = "0",     Factor = "0.0001",        Min = "0",        Max = "420000",       Unit= "KM",       AccessType= "RO" }},
        /* 72 */	{ MessagesId.MC_MNT_Trip_KM,        new DataInfo { MSGName = "MC_MNT_Trip_KM",        MSGID = "0x163",      DataType = "uint32",      ByteLen = "4",        Offset = "0",     Factor = "0.0001",        Min = "0",        Max = "420000",       Unit= "KM",       AccessType= "RO" }},
        /* 73 */	{ MessagesId.MC_MNT_ODOTime_S,      new DataInfo { MSGName = "MC_MNT_ODOTime_S",      MSGID = "0x164",      DataType = "uint32",      ByteLen = "4",        Offset = "0",     Factor = "1",     Min = "1",        Max = "0xFFFFFFFF",       Unit= "S",        AccessType= "RO" }},
        /* 74 */	{ MessagesId.MC_MNT_TripTime_S,     new DataInfo { MSGName = "MC_MNT_TripTime_S",     MSGID = "0x165",      DataType = "uint32",      ByteLen = "4",        Offset = "0",     Factor = "1",     Min = "1",        Max = "0xFFFFFFFF",       Unit= "S",        AccessType= "RO" }},
        /* 75 */	{ MessagesId.MC_MNT_TripAverageSpeed_KMH,       new DataInfo { MSGName = "MC_MNT_TripAverageSpeed_KMH",       MSGID = "0x166",      DataType = "uint16",      ByteLen = "2",        Offset = "0",     Factor = "0.1",       Min = "0",        Max = "99.9",     Unit= "KM/H",     AccessType= "RO" }},
        /* 76 */	{ MessagesId.MC_MNT_TripMaxSpeed_KMH,       new DataInfo { MSGName = "MC_MNT_TripMaxSpeed_KMH",       MSGID = "0x167",      DataType = "uint16",      ByteLen = "2",        Offset = "0",     Factor = "0.1",       Min = "0",        Max = "99.9",     Unit= "KM/H",     AccessType= "RO" }},
        /* 77 */	{ MessagesId.MC_MNT_BikeRange_KM,       new DataInfo { MSGName = "MC_MNT_BikeRange_KM",       MSGID = "0x168",      DataType = "hex",     ByteLen = "12",       Offset = "0",     Factor = "1",     Min = "0",        Max = "500",      Unit= "KM",       AccessType= "RO" }},
        /* 78 */	{ MessagesId.MC_MNT_HumanPowerRt_W,     new DataInfo { MSGName = "MC_MNT_HumanPowerRt_W",     MSGID = "0x169",      DataType = "uint16",      ByteLen = "2",        Offset = "0",     Factor = "1",     Min = "0",        Max = "2000",     Unit= "W",        AccessType= "RO" }},
        /* 79 */	{ MessagesId.MC_MNT_MotorPowerRt_W,     new DataInfo { MSGName = "MC_MNT_MotorPowerRt_W",     MSGID = "0x16A",      DataType = "uint16",      ByteLen = "2",        Offset = "0",     Factor = "1",     Min = "0",        Max = "2000",     Unit= "W",        AccessType= "RO" }},
        /* 80 */	{ MessagesId.MC_MNT_BikeServiceRequired,        new DataInfo { MSGName = "MC_MNT_BikeServiceRequired",        MSGID = "0x16B",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RO" }},
        /* 81 */	{ MessagesId.MC_MNT_EnergyConspt_kcal,      new DataInfo { MSGName = "MC_MNT_EnergyConspt_kcal",      MSGID = "0x16C",      DataType = "uint32",      ByteLen = "4",        Offset = "0",     Factor = "0.1",       Min = "0",        Max = "420000000",        Unit= string.Empty, AccessType= "RO" }},
        /* 82 */	{ MessagesId.MC_CFG_WheelSizeConfigable,        new DataInfo { MSGName = "MC_CFG_WheelSizeConfigable",        MSGID = "0x170",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RW" }},
        /* 83 */	{ MessagesId.MC_CFG_SpeedLimitConfigable,       new DataInfo { MSGName = "MC_CFG_SpeedLimitConfigable",       MSGID = "0x171",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RW" }},
        /* 84 */	{ MessagesId.MC_CFG_HmiUnitType,        new DataInfo { MSGName = "MC_CFG_HmiUnitType",        MSGID = "0x172",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RW" }},
        /* 85 */	{ MessagesId.MC_CFG_HmiLanguage,        new DataInfo { MSGName = "MC_CFG_HmiLanguage",        MSGID = "0x173",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "20",       Unit= string.Empty, AccessType= "RW" }},
        /* 86 */	{ MessagesId.MC_CFG_BatteryVoltageType,     new DataInfo { MSGName = "MC_CFG_BatteryVoltageType",     MSGID = "0x17A",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RW" }},
        /* 87 */	{ MessagesId.MC_CFG_SetBatteryCapacity_MAH,     new DataInfo { MSGName = "MC_CFG_SetBatteryCapacity_MAH",     MSGID = "0x17B",      DataType = "uint16",      ByteLen = "2",        Offset = "0",     Factor = "1",     Min = "0",        Max = "65000",        Unit= "mAH",      AccessType= "RW" }},
        /* 88 */	{ MessagesId.MC_CFG_DcCurrentLimit_A,       new DataInfo { MSGName = "MC_CFG_DcCurrentLimit_A",       MSGID = "0x17C",      DataType = "uint16",      ByteLen = "2",        Offset = "0",     Factor = "0.01",      Min = "0",        Max = "30",       Unit= "A",        AccessType= "RW" }},
        /* 89 */	{ MessagesId.MC_CFG_DcCurrentKp,        new DataInfo { MSGName = "MC_CFG_DcCurrentKp",        MSGID = "0x17D",      DataType = "float32",     ByteLen = "4",        Offset = "0",     Factor = "1",     Min = "0",        Max = "65535",        Unit= string.Empty, AccessType= "RW" }},
        /* 90 */	{ MessagesId.MC_CFG_DcCurrentKi,        new DataInfo { MSGName = "MC_CFG_DcCurrentKi",        MSGID = "0x17E",      DataType = "float32",     ByteLen = "4",        Offset = "0",     Factor = "1",     Min = "0",        Max = "65535",        Unit= string.Empty, AccessType= "RW" }},
        /* 91 */	{ MessagesId.MC_MNT_BatteryVoltage_V,       new DataInfo { MSGName = "MC_MNT_BatteryVoltage_V",       MSGID = "0x180",      DataType = "uint16",      ByteLen = "2",        Offset = "0",     Factor = "0.01",      Min = "0",        Max = "100",      Unit= "V",        AccessType= "RO" }},
        /* 92 */	{ MessagesId.MC_MNT_BatteryCurrent_A,       new DataInfo { MSGName = "MC_MNT_BatteryCurrent_A",       MSGID = "0x181",      DataType = "uint16",      ByteLen = "2",        Offset = "0",     Factor = "0.01",      Min = "0",        Max = "50",       Unit= "A",        AccessType= "RO" }},
        /* 93 */	{ MessagesId.MC_MNT_BatterySoc_PCT,     new DataInfo { MSGName = "MC_MNT_BatterySoc_PCT",     MSGID = "0x182",      DataType = "uint16",      ByteLen = "2",        Offset = "0",     Factor = "0.1",       Min = "0",        Max = "100",      Unit= "%",        AccessType= "RO" }},
        /* 94 */	{ MessagesId.MC_MNT_BatteryLow,     new DataInfo { MSGName = "MC_MNT_BatteryLow",     MSGID = "0x183",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RO" }},
        /* 95 */	{ MessagesId.MC_MNT_PCB5VPower_mV,      new DataInfo { MSGName = "MC_MNT_PCB5VPower_mV",      MSGID = "0x184",      DataType = "uint16",      ByteLen = "2",        Offset = "0",     Factor = "1",     Min = "0",        Max = "10000",        Unit= "mV",       AccessType= "RO" }},
        /* 96 */	{ MessagesId.MC_MNT_PCB6VPower_mV,      new DataInfo { MSGName = "MC_MNT_PCB6VPower_mV",      MSGID = "0x185",      DataType = "uint16",      ByteLen = "2",        Offset = "0",     Factor = "1",     Min = "0",        Max = "10000",        Unit= "mV",       AccessType= "RO" }},
        /* 97 */	{ MessagesId.MC_CFG_ThrottleAvriable,       new DataInfo { MSGName = "MC_CFG_ThrottleAvriable",       MSGID = "0x188",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RW" }},
        /* 98 */	{ MessagesId.MC_CFG_ThrottleDeviceType,     new DataInfo { MSGName = "MC_CFG_ThrottleDeviceType",     MSGID = "0x189",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "3",        Unit= string.Empty, AccessType= "RW" }},
        /* 99 */	{ MessagesId.MC_CFG_ThrottleAssistSpeedLimit_KMH,       new DataInfo { MSGName = "MC_CFG_ThrottleAssistSpeedLimit_KMH",       MSGID = "0x18A",      DataType = "uint16",      ByteLen = "2",        Offset = "0",     Factor = "0.1",       Min = "0",        Max = "99.9",     Unit= "KM/H",     AccessType= "RW" }},
        /* 100 */	{ MessagesId.MC_CFG_ThrottleVoltageMin_MV,      new DataInfo { MSGName = "MC_CFG_ThrottleVoltageMin_MV",      MSGID = "0x18B",      DataType = "uint16",      ByteLen = "2",        Offset = "0",     Factor = "1",     Min = "0",        Max = "5000",     Unit= "mV",       AccessType= "RW" }},
        /* 101 */	{ MessagesId.MC_CFG_ThrottleVoltageMax_MV,      new DataInfo { MSGName = "MC_CFG_ThrottleVoltageMax_MV",      MSGID = "0x18C",      DataType = "uint16",      ByteLen = "2",        Offset = "0",     Factor = "1",     Min = "0",        Max = "5000",     Unit= "mV",       AccessType= "RW" }},
        /* 102 */	{ MessagesId.MC_CFG_ThrottleVoltageActived_MV,      new DataInfo { MSGName = "MC_CFG_ThrottleVoltageActived_MV",      MSGID = "0x18D",      DataType = "uint16",      ByteLen = "2",        Offset = "0",     Factor = "1",     Min = "0",        Max = "5000",     Unit= "mV",       AccessType= "RW" }},
        /* 103 */	{ MessagesId.MC_CFG_ThrottleVoltageInactived_MV,        new DataInfo { MSGName = "MC_CFG_ThrottleVoltageInactived_MV",        MSGID = "0x18E",      DataType = "uint16",      ByteLen = "2",        Offset = "0",     Factor = "1",     Min = "0",        Max = "5000",     Unit= "mV",       AccessType= "RW" }},
        /* 104 */	{ MessagesId.MC_CFG_ThrottleActiveTime_S,       new DataInfo { MSGName = "MC_CFG_ThrottleActiveTime_S",       MSGID = "0x18F",      DataType = "uint16",      ByteLen = "2",        Offset = "0",     Factor = "1",     Min = "0",        Max = "60000",        Unit= "S",        AccessType= "RW" }},
        /* 105 */	{ MessagesId.MC_MNT_ThrottleState,      new DataInfo { MSGName = "MC_MNT_ThrottleState",      MSGID = "0x190",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "2",        Unit= string.Empty, AccessType= "RO" }},
        /* 106 */	{ MessagesId.MC_MNT_ThrottleVoltage_MV,     new DataInfo { MSGName = "MC_MNT_ThrottleVoltage_MV",     MSGID = "0x191",      DataType = "uint16",      ByteLen = "2",        Offset = "0",     Factor = "1",     Min = "0",        Max = "5000",     Unit= "mV",       AccessType= "RO" }},
        /* 107 */	{ MessagesId.MC_MNT_ThrottleOut_PCT,        new DataInfo { MSGName = "MC_MNT_ThrottleOut_PCT",        MSGID = "0x192",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "100",      Unit= "%",        AccessType= "RO" }},
        /* 108 */	{ MessagesId.MC_MNT_ThrottleError,      new DataInfo { MSGName = "MC_MNT_ThrottleError",      MSGID = "0x193",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "100",      Unit= string.Empty, AccessType= "RO" }},
        /* 109 */	{ MessagesId.MC_CFG_TorqSensVoltMin_MV,     new DataInfo { MSGName = "MC_CFG_TorqSensVoltMin_MV",     MSGID = "0x198",      DataType = "uint16",      ByteLen = "2",        Offset = "0",     Factor = "1",     Min = "0",        Max = "5000",     Unit= "mV",       AccessType= "RW" }},
        /* 110 */	{ MessagesId.MC_CFG_TorqSensVoltMax_MV,     new DataInfo { MSGName = "MC_CFG_TorqSensVoltMax_MV",     MSGID = "0x199",      DataType = "uint16",      ByteLen = "2",        Offset = "0",     Factor = "1",     Min = "0",        Max = "5000",     Unit= "mV",       AccessType= "RW" }},
        /* 111 */	{ MessagesId.MC_CFG_TorqSensSensitivity_MVpNM,      new DataInfo { MSGName = "MC_CFG_TorqSensSensitivity_MVpNM",      MSGID = "0x19A",      DataType = "uint16",      ByteLen = "2",        Offset = "0",     Factor = "1",     Min = "0",        Max = "100",      Unit= "mV/NM",        AccessType= "RW" }},
        /* 112 */	{ MessagesId.MC_MNT_TorqSensState,      new DataInfo { MSGName = "MC_MNT_TorqSensState",      MSGID = "0x19B",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "0xFF",     Unit= string.Empty, AccessType= "RO" }},
        /* 113 */	{ MessagesId.MC_MNT_TorqSensVoltage_MV,     new DataInfo { MSGName = "MC_MNT_TorqSensVoltage_MV",     MSGID = "0x19C",      DataType = "uint16",      ByteLen = "2",        Offset = "0",     Factor = "1",     Min = "0",        Max = "5000",     Unit= "mV",       AccessType= "RO" }},
        /* 114 */	{ MessagesId.MC_MNT_TorqSensVoltageZero_MV,     new DataInfo { MSGName = "MC_MNT_TorqSensVoltageZero_MV",     MSGID = "0x19D",      DataType = "uint16",      ByteLen = "2",        Offset = "0",     Factor = "1",     Min = "0",        Max = "5000",     Unit= "mV",       AccessType= "RO" }},
        /* 115 */	{ MessagesId.MC_MNT_TorqueValue_NM,     new DataInfo { MSGName = "MC_MNT_TorqueValue_NM",     MSGID = "0x19E",      DataType = "uint8",       ByteLen = "2",        Offset = "0",     Factor = "0.1",       Min = "0",        Max = "200",      Unit= "NM",       AccessType= "RO" }},
        /* 116 */	{ MessagesId.MC_CFG_CadSensPulseInCycle,        new DataInfo { MSGName = "MC_CFG_CadSensPulseInCycle",        MSGID = "0x19F",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "100",      Unit= string.Empty, AccessType= "RW" }},
        /* 117 */	{ MessagesId.MC_CFG_CadSensDuty_PCT,        new DataInfo { MSGName = "MC_CFG_CadSensDuty_PCT",        MSGID = "0x200",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "100",      Unit= "%",        AccessType= "RW" }},
        /* 118 */	{ MessagesId.MC_MNT_CadSensDirInput,        new DataInfo { MSGName = "MC_MNT_CadSensDirInput",        MSGID = "0x202",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RO" }},
        /* 119 */	{ MessagesId.MC_MNT_CadSensInput,       new DataInfo { MSGName = "MC_MNT_CadSensInput",       MSGID = "0x203",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RO" }},
        /* 120 */	{ MessagesId.MC_MNT_CadSensPulseCount,      new DataInfo { MSGName = "MC_MNT_CadSensPulseCount",      MSGID = "0x204",      DataType = "uint16",      ByteLen = "2",        Offset = "0",     Factor = "1",     Min = "0",        Max = "65535",        Unit= string.Empty, AccessType= "RO" }},
        /* 121 */	{ MessagesId.MC_MNT_CadSensValue_RPM,       new DataInfo { MSGName = "MC_MNT_CadSensValue_RPM",       MSGID = "0x205",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "250",      Unit= "RPM",      AccessType= "RO" }},
        /* 122 */	{ MessagesId.MC_MNT_CadSensDirection,       new DataInfo { MSGName = "MC_MNT_CadSensDirection",       MSGID = "0x206",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RO" }},
        /* 123 */	{ MessagesId.MC_MNT_CadSensError,       new DataInfo { MSGName = "MC_MNT_CadSensError",       MSGID = "0x207",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "0xFF",     Unit= string.Empty, AccessType= "RO" }},
        /* 124 */	{ MessagesId.MC_CFG_SpdSensPulseInCycle,        new DataInfo { MSGName = "MC_CFG_SpdSensPulseInCycle",        MSGID = "0x210",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "32",       Unit= string.Empty, AccessType= "RW" }},
        /* 125 */	{ MessagesId.MC_CFG_SpeedAdjustFactor,      new DataInfo { MSGName = "MC_CFG_SpeedAdjustFactor",      MSGID = "0x211",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "0.01",      Min = "0.8",      Max = "1.2",      Unit= string.Empty, AccessType= "RW" }},
        /* 126 */	{ MessagesId.MC_MNT_SpdSensInput,       new DataInfo { MSGName = "MC_MNT_SpdSensInput",       MSGID = "0x212",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RO" }},
        /* 127 */	{ MessagesId.MC_MNT_SpdSensPulseCount,      new DataInfo { MSGName = "MC_MNT_SpdSensPulseCount",      MSGID = "0x213",      DataType = "uint16",      ByteLen = "2",        Offset = "0",     Factor = "1",     Min = "0",        Max = "65535",        Unit= string.Empty, AccessType= "RO" }},
        /* 128 */	{ MessagesId.MC_MNT_WheelSpeed_RPM,     new DataInfo { MSGName = "MC_MNT_WheelSpeed_RPM",     MSGID = "0x214",      DataType = "uint16",      ByteLen = "2",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1000",     Unit= "RPM",      AccessType= "RO" }},
        /* 129 */	{ MessagesId.MC_MNT_BikeSpeed_KMH,      new DataInfo { MSGName = "MC_MNT_BikeSpeed_KMH",      MSGID = "0x215",      DataType = "uint16",      ByteLen = "2",        Offset = "0",     Factor = "0.1",       Min = "0",        Max = "99.9",     Unit= "KM/H",     AccessType= "RO" }},
        /* 130 */	{ MessagesId.MC_MNT_SpdSensError,       new DataInfo { MSGName = "MC_MNT_SpdSensError",       MSGID = "0x216",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RO" }},
        /* 131 */	{ MessagesId.MC_MNT_BrakeSensorInput,       new DataInfo { MSGName = "MC_MNT_BrakeSensorInput",       MSGID = "0x217",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RO" }},
        /* 132 */	{ MessagesId.MC_MNT_BrakeSensorStatus,      new DataInfo { MSGName = "MC_MNT_BrakeSensorStatus",      MSGID = "0x218",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RO" }},
        /* 133 */	{ MessagesId.MC_MNT_BrakeSensorError,       new DataInfo { MSGName = "MC_MNT_BrakeSensorError",       MSGID = "0x219",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RO" }},
        /* 134 */	{ MessagesId.MC_CFG_GearSensorAvriable,     new DataInfo { MSGName = "MC_CFG_GearSensorAvriable",     MSGID = "0x21C",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RW" }},
        /* 135 */	{ MessagesId.MC_CFG_GearSensorActiveTime_MS,        new DataInfo { MSGName = "MC_CFG_GearSensorActiveTime_MS",        MSGID = "0x21D",      DataType = "uint16",      ByteLen = "2",        Offset = "0",     Factor = "1",     Min = "0",        Max = "65535",        Unit= "ms",       AccessType= "RW" }},
        /* 136 */	{ MessagesId.MC_CFG_GearSensorDrive_PCT,        new DataInfo { MSGName = "MC_CFG_GearSensorDrive_PCT",        MSGID = "0x21E",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "100",      Unit= "%",        AccessType= "RW" }},
        /* 137 */	{ MessagesId.MC_MNT_GearSensorInput,        new DataInfo { MSGName = "MC_MNT_GearSensorInput",        MSGID = "0x21F",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RO" }},
        /* 138 */	{ MessagesId.MC_MNT_GearSensorStatus,       new DataInfo { MSGName = "MC_MNT_GearSensorStatus",       MSGID = "0x220",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "0xFF",     Unit= string.Empty, AccessType= "RO" }},
        /* 139 */	{ MessagesId.MC_MNT_GearSensorError,        new DataInfo { MSGName = "MC_MNT_GearSensorError",        MSGID = "0x221",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "0xFF",     Unit= string.Empty, AccessType= "RO" }},
        /* 140 */	{ MessagesId.MC_CFG_LightOperateAvriable,       new DataInfo { MSGName = "MC_CFG_LightOperateAvriable",       MSGID = "0x224",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RW" }},
        /* 141 */	{ MessagesId.MC_CFG_LightWorkMode,      new DataInfo { MSGName = "MC_CFG_LightWorkMode",      MSGID = "0x225",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "3",        Unit= string.Empty, AccessType= "RW" }},
        /* 142 */	{ MessagesId.MC_CFG_SetFrontLightPwm_PCT,       new DataInfo { MSGName = "MC_CFG_SetFrontLightPwm_PCT",       MSGID = "0x226",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "100",      Unit= "%",        AccessType= "RW" }},
        /* 143 */	{ MessagesId.MC_CFG_BrakeLightAvriable,     new DataInfo { MSGName = "MC_CFG_BrakeLightAvriable",     MSGID = "0x227",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RW" }},
        /* 144 */	{ MessagesId.MC_CFG_SetBrakeLowLightPwm_PCT,        new DataInfo { MSGName = "MC_CFG_SetBrakeLowLightPwm_PCT",        MSGID = "0x228",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "100",      Unit= "%",        AccessType= "RW" }},
        /* 145 */	{ MessagesId.MC_CFG_SetBrakeHighLightPwm_PCT,       new DataInfo { MSGName = "MC_CFG_SetBrakeHighLightPwm_PCT",       MSGID = "0x229",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "100",      Unit= "%",        AccessType= "RW" }},
        /* 146 */	{ MessagesId.MC_CTL_FrontLightOn,       new DataInfo { MSGName = "MC_CTL_FrontLightOn",       MSGID = "0x22A",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RW" }},
        /* 147 */	{ MessagesId.MC_CTL_RearLightOn,        new DataInfo { MSGName = "MC_CTL_RearLightOn",        MSGID = "0x22B",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RW" }},
        /* 148 */	{ MessagesId.MC_CTL_LightAuto,      new DataInfo { MSGName = "MC_CTL_LightAuto",      MSGID = "0x22C",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RW" }},
        /* 149 */	{ MessagesId.MC_CTL_BrakeLightOn,       new DataInfo { MSGName = "MC_CTL_BrakeLightOn",       MSGID = "0x22D",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RW" }},
        /* 150 */	{ MessagesId.MC_MNT_FrontLightError,        new DataInfo { MSGName = "MC_MNT_FrontLightError",        MSGID = "0x22E",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RO" }},
        /* 151 */	{ MessagesId.MC_MNT_RearLightError,     new DataInfo { MSGName = "MC_MNT_RearLightError",     MSGID = "0x22F",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RO" }},
        /* 152 */	{ MessagesId.MC_CFG_MotorLd_H,      new DataInfo { MSGName = "MC_CFG_MotorLd_H",      MSGID = "0x230",      DataType = "float32",     ByteLen = "4",        Offset = "0",     Factor = "1",     Min = "0",        Max = "65535",        Unit= "H",        AccessType= "RW" }},
        /* 153 */	{ MessagesId.MC_CFG_MotorLq_H,      new DataInfo { MSGName = "MC_CFG_MotorLq_H",      MSGID = "0x231",      DataType = "float32",     ByteLen = "4",        Offset = "0",     Factor = "1",     Min = "0",        Max = "65535",        Unit= "H",        AccessType= "RW" }},
        /* 154 */	{ MessagesId.MC_CFG_MotorRs_OHM,        new DataInfo { MSGName = "MC_CFG_MotorRs_OHM",        MSGID = "0x232",      DataType = "float32",     ByteLen = "4",        Offset = "0",     Factor = "1",     Min = "0",        Max = "65535",        Unit= "Ohm",      AccessType= "RW" }},
        /* 155 */	{ MessagesId.MC_CFG_MotorFlux_VpHZ,     new DataInfo { MSGName = "MC_CFG_MotorFlux_VpHZ",     MSGID = "0x233",      DataType = "float32",     ByteLen = "4",        Offset = "0",     Factor = "1",     Min = "0",        Max = "65535",        Unit= "V/Hz",     AccessType= "RW" }},
        /* 156 */	{ MessagesId.MC_CFG_MotorPoles,     new DataInfo { MSGName = "MC_CFG_MotorPoles",     MSGID = "0x234",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "20",       Unit= string.Empty, AccessType= "RW" }},
        /* 157 */	{ MessagesId.MC_CFG_MotorIqKp,      new DataInfo { MSGName = "MC_CFG_MotorIqKp",      MSGID = "0x235",      DataType = "float32",     ByteLen = "4",        Offset = "0",     Factor = "1",     Min = "0",        Max = "65535",        Unit= string.Empty, AccessType= "RW" }},
        /* 158 */	{ MessagesId.MC_CFG_MotorIqKi,      new DataInfo { MSGName = "MC_CFG_MotorIqKi",      MSGID = "0x236",      DataType = "float32",     ByteLen = "4",        Offset = "0",     Factor = "1",     Min = "0",        Max = "65535",        Unit= string.Empty, AccessType= "RW" }},
        /* 159 */	{ MessagesId.MC_CFG_MotorIdKp,      new DataInfo { MSGName = "MC_CFG_MotorIdKp",      MSGID = "0x237",      DataType = "float32",     ByteLen = "4",        Offset = "0",     Factor = "1",     Min = "0",        Max = "65535",        Unit= string.Empty, AccessType= "RW" }},
        /* 160 */	{ MessagesId.MC_CFG_MotorIdKi,      new DataInfo { MSGName = "MC_CFG_MotorIdKi",      MSGID = "0x238",      DataType = "float32",     ByteLen = "4",        Offset = "0",     Factor = "1",     Min = "0",        Max = "65535",        Unit= string.Empty, AccessType= "RW" }},
        /* 161 */	{ MessagesId.MC_CFG_MotorSpeedKp,       new DataInfo { MSGName = "MC_CFG_MotorSpeedKp",       MSGID = "0x239",      DataType = "float32",     ByteLen = "4",        Offset = "0",     Factor = "1",     Min = "0",        Max = "65535",        Unit= string.Empty, AccessType= "RW" }},
        /* 162 */	{ MessagesId.MC_CFG_MotorSpeedKi,       new DataInfo { MSGName = "MC_CFG_MotorSpeedKi",       MSGID = "0x23A",      DataType = "float32",     ByteLen = "4",        Offset = "0",     Factor = "1",     Min = "0",        Max = "65535",        Unit= string.Empty, AccessType= "RW" }},
        /* 163 */	{ MessagesId.MC_CFG_MotorOvmEnable,     new DataInfo { MSGName = "MC_CFG_MotorOvmEnable",     MSGID = "0x23B",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RW" }},
        /* 164 */	{ MessagesId.MC_CFG_MotorFwcEnable,     new DataInfo { MSGName = "MC_CFG_MotorFwcEnable",     MSGID = "0x23C",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RW" }},
        /* 165 */	{ MessagesId.MC_CFG_MotorMtpaEnable,        new DataInfo { MSGName = "MC_CFG_MotorMtpaEnable",        MSGID = "0x23D",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RW" }},
        /* 166 */	{ MessagesId.MC_CFG_RsOnlineEnable,     new DataInfo { MSGName = "MC_CFG_RsOnlineEnable",     MSGID = "0x23E",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RW" }},
        /* 167 */	{ MessagesId.MC_CFG_MotorAngleSensorType,       new DataInfo { MSGName = "MC_CFG_MotorAngleSensorType",       MSGID = "0x23F",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "2",        Unit= string.Empty, AccessType= "RW" }},
        /* 168 */	{ MessagesId.MC_CFG_MotorHallAngleCW,       new DataInfo { MSGName = "MC_CFG_MotorHallAngleCW",       MSGID = "0x240",      DataType = "uint16",      ByteLen = "12",       Offset = "-3.1416",       Factor = "0.0001",        Min = "-3.1416",      Max = "3.1416",       Unit= string.Empty, AccessType= "RW" }},
        /* 169 */	{ MessagesId.MC_CFG_MotorHallAngleCCW,      new DataInfo { MSGName = "MC_CFG_MotorHallAngleCCW",      MSGID = "0x241",      DataType = "uint16",      ByteLen = "12",       Offset = "-3.1416",       Factor = "0.0001",        Min = "-3.1416",      Max = "3.1416",       Unit= string.Empty, AccessType= "RW" }},
        /* 170 */	{ MessagesId.MC_CFG_MaxPhaseCurrent_A,      new DataInfo { MSGName = "MC_CFG_MaxPhaseCurrent_A",      MSGID = "0x242",      DataType = "uint16",      ByteLen = "2",        Offset = "0",     Factor = "0.01",      Min = "0",        Max = "100",      Unit= "A",        AccessType= "RW" }},
        /* 171 */	{ MessagesId.MC_CFG_MotorMaxTorqueRiseRate_NMpS,        new DataInfo { MSGName = "MC_CFG_MotorMaxTorqueRiseRate_NMpS",        MSGID = "0x243",      DataType = "uint8",       ByteLen = "2",        Offset = "0",     Factor = "1",     Min = "10",       Max = "2000",     Unit= "NM/S",     AccessType= "RW" }},
        /* 172 */	{ MessagesId.MC_CFG_MotorSpinDirection,     new DataInfo { MSGName = "MC_CFG_MotorSpinDirection",     MSGID = "0x244",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RW" }},
        /* 173 */	{ MessagesId.MC_CFG_MotorRatedPower_W,      new DataInfo { MSGName = "MC_CFG_MotorRatedPower_W",      MSGID = "0x245",      DataType = "uint16",      ByteLen = "2",        Offset = "0",     Factor = "1",     Min = "0",        Max = "65000",        Unit= "W",        AccessType= "RW" }},
        /* 174 */	{ MessagesId.MC_CFG_MotorGearRatio,     new DataInfo { MSGName = "MC_CFG_MotorGearRatio",     MSGID = "0x246",      DataType = "float32",     ByteLen = "4",        Offset = "0",     Factor = "1",     Min = "0",        Max = "100",      Unit= string.Empty, AccessType= "RW" }},
        /* 175 */	{ MessagesId.MC_CTL_MotorControlByDiag,     new DataInfo { MSGName = "MC_CTL_MotorControlByDiag",     MSGID = "0x247",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RW" }},
        /* 176 */	{ MessagesId.MC_CTL_MotorIdentyEnable,      new DataInfo { MSGName = "MC_CTL_MotorIdentyEnable",      MSGID = "0x248",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RW" }},
        /* 177 */	{ MessagesId.MC_CTL_MotorEnabled,       new DataInfo { MSGName = "MC_CTL_MotorEnabled",       MSGID = "0x249",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RW" }},
        /* 178 */	{ MessagesId.MC_CTL_MotorDriveMode,     new DataInfo { MSGName = "MC_CTL_MotorDriveMode",     MSGID = "0x24A",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RW" }},
        /* 179 */	{ MessagesId.MC_CTL_MotorPhaseCurrentRef_A,     new DataInfo { MSGName = "MC_CTL_MotorPhaseCurrentRef_A",     MSGID = "0x24B",      DataType = "int16",       ByteLen = "2",        Offset = "0",     Factor = "0.01",      Min = "-100",     Max = "100",      Unit= "A",        AccessType= "RW" }},
        /* 180 */	{ MessagesId.MC_CTL_MotorSpeedRef_RPM,      new DataInfo { MSGName = "MC_CTL_MotorSpeedRef_RPM",      MSGID = "0x24C",      DataType = "int16",       ByteLen = "2",        Offset = "0",     Factor = "1",     Min = "-30000",       Max = "30000",        Unit= "RPM",      AccessType= "RW" }},
        /* 181 */	{ MessagesId.MC_CTL_MotorSpeedRiseRateRef_RPMpS,        new DataInfo { MSGName = "MC_CTL_MotorSpeedRiseRateRef_RPMpS",        MSGID = "0x24D",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "250",      Unit= "RPM/S",        AccessType= "RW" }},
        /* 182 */	{ MessagesId.MC_CTL_HallAngleCalibrationEnable,     new DataInfo { MSGName = "MC_CTL_HallAngleCalibrationEnable",     MSGID = "0x24E",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RW" }},
        /* 183 */	{ MessagesId.MC_MNT_HallAngleCalibratResult,        new DataInfo { MSGName = "MC_MNT_HallAngleCalibratResult",        MSGID = "0x24F",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RO" }},
        /* 184 */	{ MessagesId.MC_MNT_MotorSpeed_RPM,     new DataInfo { MSGName = "MC_MNT_MotorSpeed_RPM",     MSGID = "0x250",      DataType = "uint16",      ByteLen = "2",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1000",     Unit= "RPM",      AccessType= "RO" }},
        /* 185 */	{ MessagesId.MC_MNT_SingalMotorSpeed_RPM,       new DataInfo { MSGName = "MC_MNT_SingalMotorSpeed_RPM",       MSGID = "0x251",      DataType = "uint16",      ByteLen = "2",        Offset = "0",     Factor = "1",     Min = "0",        Max = "10000",        Unit= "RPM",      AccessType= "RO" }},
        /* 186 */	{ MessagesId.MC_MNT_MotorPhaseCurrent_A,        new DataInfo { MSGName = "MC_MNT_MotorPhaseCurrent_A",        MSGID = "0x252",      DataType = "int32",       ByteLen = "2",        Offset = "0",     Factor = "0.01",      Min = "-100",     Max = "100",      Unit= "A",        AccessType= "RO" }},
        /* 187 */	{ MessagesId.MC_MNT_MotorTorque_NM,     new DataInfo { MSGName = "MC_MNT_MotorTorque_NM",     MSGID = "0x253",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "250",      Unit= "NM",       AccessType= "RO" }},
        /* 188 */	{ MessagesId.MC_MNT_MotorState,     new DataInfo { MSGName = "MC_MNT_MotorState",     MSGID = "0x254",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "0xFF",     Unit= string.Empty, AccessType= "RO" }},
        /* 189 */	{ MessagesId.MC_MNT_MotorEstState,      new DataInfo { MSGName = "MC_MNT_MotorEstState",      MSGID = "0x255",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "0xFF",     Unit= string.Empty, AccessType= "RO" }},
        /* 190 */	{ MessagesId.MC_MNT_RsOnline_OHM,       new DataInfo { MSGName = "MC_MNT_RsOnline_OHM",       MSGID = "0x256",      DataType = "float32",     ByteLen = "4",        Offset = "0",     Factor = "1",     Min = "0",        Max = "100",      Unit= "Ohm",      AccessType= "RO" }},
        /* 191 */	{ MessagesId.MC_MNT_MotorHallState,     new DataInfo { MSGName = "MC_MNT_MotorHallState",     MSGID = "0x257",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "7",        Unit= string.Empty, AccessType= "RO" }},
        /* 192 */	{ MessagesId.MC_CTL_EncoderCalibrateEnable,     new DataInfo { MSGName = "MC_CTL_EncoderCalibrateEnable",     MSGID = "0x258",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RW" }},
        /* 193 */	{ MessagesId.MC_CTL_EncoderSinCosUpdateEnable,      new DataInfo { MSGName = "MC_CTL_EncoderSinCosUpdateEnable",      MSGID = "0x259",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RW" }},
        /* 194 */	{ MessagesId.MC_CTL_EncoderAE_UpdateEnable,     new DataInfo { MSGName = "MC_CTL_EncoderAE_UpdateEnable",     MSGID = "0x25A",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RW" }},
        /* 195 */	{ MessagesId.MC_MNT_EncoderCalibrateResult,     new DataInfo { MSGName = "MC_MNT_EncoderCalibrateResult",     MSGID = "0x25B",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RO" }},
        /* 196 */	{ MessagesId.MC_MNT_EncoderCalibratePhase,      new DataInfo { MSGName = "MC_MNT_EncoderCalibratePhase",      MSGID = "0x25C",      DataType = "hex",     ByteLen = "2",        Offset = "0",     Factor = "1",     Min = "0",        Max = "255",      Unit= string.Empty, AccessType= "RW" }},
        /* 197 */	{ MessagesId.MC_MNT_EncoderAnglephaseAE,        new DataInfo { MSGName = "MC_MNT_EncoderAnglephaseAE",        MSGID = "0x25D",      DataType = "int32",       ByteLen = "4",        Offset = "0",     Factor = "0.00001",       Min = "-3.14159",     Max = "3.14159",      Unit= string.Empty, AccessType= "RO" }},
        /* 198 */	{ MessagesId.MC_MNT_EncoderSinSourceMAX,        new DataInfo { MSGName = "MC_MNT_EncoderSinSourceMAX",        MSGID = "0x25E",      DataType = "int32",       ByteLen = "4",        Offset = "0",     Factor = "0.00001",       Min = "-21474",       Max = "21474",        Unit= string.Empty, AccessType= "RO" }},
        /* 199 */	{ MessagesId.MC_MNT_EncoderSinSourceMIN,        new DataInfo { MSGName = "MC_MNT_EncoderSinSourceMIN",        MSGID = "0x25F",      DataType = "int32",       ByteLen = "4",        Offset = "0",     Factor = "0.00001",       Min = "-21474",       Max = "21474",        Unit= string.Empty, AccessType= "RO" }},
        /* 200 */	{ MessagesId.MC_MNT_EncoderSinSourceOffset,     new DataInfo { MSGName = "MC_MNT_EncoderSinSourceOffset",     MSGID = "0x260",      DataType = "int32",       ByteLen = "4",        Offset = "0",     Factor = "0.00001",       Min = "-21474",       Max = "21474",        Unit= string.Empty, AccessType= "RO" }},
        /* 201 */	{ MessagesId.MC_MNT_EncoderSinSourceRange,      new DataInfo { MSGName = "MC_MNT_EncoderSinSourceRange",      MSGID = "0x261",      DataType = "int32",       ByteLen = "4",        Offset = "0",     Factor = "0.00001",       Min = "-21474",       Max = "21474",        Unit= string.Empty, AccessType= "RO" }},
        /* 202 */	{ MessagesId.MC_MNT_EncoderCosSourceMAX,        new DataInfo { MSGName = "MC_MNT_EncoderCosSourceMAX",        MSGID = "0x263",      DataType = "int32",       ByteLen = "4",        Offset = "0",     Factor = "0.00001",       Min = "-21474",       Max = "21474",        Unit= string.Empty, AccessType= "RO" }},
        /* 203 */	{ MessagesId.MC_MNT_EncoderCosSourceMIN,        new DataInfo { MSGName = "MC_MNT_EncoderCosSourceMIN",        MSGID = "0x264",      DataType = "int32",       ByteLen = "4",        Offset = "0",     Factor = "0.00001",       Min = "-21474",       Max = "21474",        Unit= string.Empty, AccessType= "RO" }},
        /* 204 */	{ MessagesId.MC_MNT_EncoderCosSourceOffset,     new DataInfo { MSGName = "MC_MNT_EncoderCosSourceOffset",     MSGID = "0x265",      DataType = "int32",       ByteLen = "4",        Offset = "0",     Factor = "0.00001",       Min = "-21474",       Max = "21474",        Unit= string.Empty, AccessType= "RO" }},
        /* 205 */	{ MessagesId.MC_MNT_EncoderCosSourceRange,      new DataInfo { MSGName = "MC_MNT_EncoderCosSourceRange",      MSGID = "0x266",      DataType = "int32",       ByteLen = "4",        Offset = "0",     Factor = "0.00001",       Min = "-21474",       Max = "21474",        Unit= string.Empty, AccessType= "RO" }},
        /* 206 */	{ MessagesId.MC_MNT_EncoderCDS_MAX,     new DataInfo { MSGName = "MC_MNT_EncoderCDS_MAX",     MSGID = "0x268",      DataType = "int32",       ByteLen = "4",        Offset = "0",     Factor = "0.00001",       Min = "-21474",       Max = "21474",        Unit= string.Empty, AccessType= "RO" }},
        /* 207 */	{ MessagesId.MC_MNT_EncoderCDS_MIN,     new DataInfo { MSGName = "MC_MNT_EncoderCDS_MIN",     MSGID = "0x269",      DataType = "int32",       ByteLen = "4",        Offset = "0",     Factor = "0.00001",       Min = "-21474",       Max = "21474",        Unit= string.Empty, AccessType= "RO" }},
        /* 208 */	{ MessagesId.MC_MNT_EncoderCDS_Offset,      new DataInfo { MSGName = "MC_MNT_EncoderCDS_Offset",      MSGID = "0x26A",      DataType = "int32",       ByteLen = "4",        Offset = "0",     Factor = "0.00001",       Min = "-21474",       Max = "21474",        Unit= string.Empty, AccessType= "RO" }},
        /* 209 */	{ MessagesId.MC_MNT_EncoderCDS_Range,       new DataInfo { MSGName = "MC_MNT_EncoderCDS_Range",       MSGID = "0x26B",      DataType = "int32",       ByteLen = "4",        Offset = "0",     Factor = "0.00001",       Min = "-21474",       Max = "21474",        Unit= string.Empty, AccessType= "RO" }},
        /* 210 */	{ MessagesId.MC_MNT_EncoderCPS_MAX,     new DataInfo { MSGName = "MC_MNT_EncoderCPS_MAX",     MSGID = "0x26C",      DataType = "int32",       ByteLen = "4",        Offset = "0",     Factor = "0.00001",       Min = "-21474",       Max = "21474",        Unit= string.Empty, AccessType= "RO" }},
        /* 211 */	{ MessagesId.MC_MNT_EncoderCPS_MIN,     new DataInfo { MSGName = "MC_MNT_EncoderCPS_MIN",     MSGID = "0x26D",      DataType = "int32",       ByteLen = "4",        Offset = "0",     Factor = "0.00001",       Min = "-21474",       Max = "21474",        Unit= string.Empty, AccessType= "RO" }},
        /* 212 */	{ MessagesId.MC_MNT_EncoderCPS_Offset,      new DataInfo { MSGName = "MC_MNT_EncoderCPS_Offset",      MSGID = "0x26E",      DataType = "int32",       ByteLen = "4",        Offset = "0",     Factor = "0.00001",       Min = "-21474",       Max = "21474",        Unit= string.Empty, AccessType= "RO" }},
        /* 213 */	{ MessagesId.MC_MNT_EncoderCPS_Range,       new DataInfo { MSGName = "MC_MNT_EncoderCPS_Range",       MSGID = "0x26F",      DataType = "int32",       ByteLen = "4",        Offset = "0",     Factor = "0.00001",       Min = "-21474",       Max = "21474",        Unit= string.Empty, AccessType= "RO" }},
        /* 214 */	{ MessagesId.MC_CFG_AssistAlgorithmType,        new DataInfo { MSGName = "MC_CFG_AssistAlgorithmType",        MSGID = "0x270",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "2",        Unit= string.Empty, AccessType= "RW" }},
        /* 215 */	{ MessagesId.MC_CFG_AstLvl_AssistRatio_PCT,     new DataInfo { MSGName = "MC_CFG_AstLvl_AssistRatio_PCT",     MSGID = "0x271",      DataType = "hex",     ByteLen = "8",        Offset = "0",     Factor = "1",     Min = "10",       Max = "100",      Unit= "%",        AccessType= "RW" }},
        /* 216 */	{ MessagesId.MC_CFG_AstLvl_AssistTorque_PCT,        new DataInfo { MSGName = "MC_CFG_AstLvl_AssistTorque_PCT",        MSGID = "0x272",      DataType = "hex",     ByteLen = "8",        Offset = "0",     Factor = "1",     Min = "10",       Max = "100",      Unit= "%",        AccessType= "RW" }},
        /* 217 */	{ MessagesId.MC_CFG_AstLvl_AssistDCCurrent_PCT,     new DataInfo { MSGName = "MC_CFG_AstLvl_AssistDCCurrent_PCT",     MSGID = "0x273",      DataType = "hex",     ByteLen = "8",        Offset = "0",     Factor = "1",     Min = "10",       Max = "100",      Unit= "%",        AccessType= "RW" }},
        /* 218 */	{ MessagesId.MC_CFG_AstLvl_AssistSpeed_PCT,     new DataInfo { MSGName = "MC_CFG_AstLvl_AssistSpeed_PCT",     MSGID = "0x274",      DataType = "hex",     ByteLen = "8",        Offset = "0",     Factor = "1",     Min = "0",        Max = "100",      Unit= "%",        AccessType= "RW" }},
        /* 219 */	{ MessagesId.MC_CFG_AstLvl_AssistResponse_PCT,      new DataInfo { MSGName = "MC_CFG_AstLvl_AssistResponse_PCT",      MSGID = "0x275",      DataType = "hex",     ByteLen = "8",        Offset = "0",     Factor = "1",     Min = "0",        Max = "200",      Unit= "%",        AccessType= "RW" }},
        /* 220 */	{ MessagesId.MC_CFG_Assist_StartupCadenceAngle,     new DataInfo { MSGName = "MC_CFG_Assist_StartupCadenceAngle",     MSGID = "0x276",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "2",     Min = "0",        Max = "360",      Unit= "°",        AccessType= "RW" }},
        /* 221 */	{ MessagesId.MC_CFG_Assist_StartupCadence_RPM,      new DataInfo { MSGName = "MC_CFG_Assist_StartupCadence_RPM",      MSGID = "0x277",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "60",       Unit= "RPM",      AccessType= "RW" }},
        /* 222 */	{ MessagesId.MC_CFG_Assist_StartupTorque_NM,        new DataInfo { MSGName = "MC_CFG_Assist_StartupTorque_NM",        MSGID = "0x278",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "250",      Unit= "NM",       AccessType= "RW" }},
        /* 223 */	{ MessagesId.MC_CFG_Smart_ComfortTorqueMin_NM,      new DataInfo { MSGName = "MC_CFG_Smart_ComfortTorqueMin_NM",      MSGID = "0x279",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "250",      Unit= "NM",       AccessType= "RW" }},
        /* 224 */	{ MessagesId.MC_CFG_Smart_ComfortTorqueMax_NM,      new DataInfo { MSGName = "MC_CFG_Smart_ComfortTorqueMax_NM",      MSGID = "0x27A",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "250",      Unit= "NM",       AccessType= "RW" }},
        /* 225 */	{ MessagesId.MC_CFG_SpeedLimitOffsetDecrease_KMH,       new DataInfo { MSGName = "MC_CFG_SpeedLimitOffsetDecrease_KMH",       MSGID = "0x27B",      DataType = "uint8",       ByteLen = "1",        Offset = "-25",       Factor = "0.1",       Min = "-25",      Max = "0",        Unit= "KM/H",     AccessType= "RW" }},
        /* 226 */	{ MessagesId.MC_CFG_SpeedLimitOffsetStop_KMH,       new DataInfo { MSGName = "MC_CFG_SpeedLimitOffsetStop_KMH",       MSGID = "0x27C",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "0.1",       Min = "0",        Max = "25",       Unit= "KM/H",     AccessType= "RW" }},
        /* 227 */	{ MessagesId.MC_CFG_MaxAlgorithmTorque_NM,      new DataInfo { MSGName = "MC_CFG_MaxAlgorithmTorque_NM",      MSGID = "0x27D",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "250",      Unit= "NM",       AccessType= "RW" }},
        /* 228 */	{ MessagesId.MC_CFG_SoftStartEnable,        new DataInfo { MSGName = "MC_CFG_SoftStartEnable",        MSGID = "0x27E",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RW" }},
        /* 229 */	{ MessagesId.MC_CFG_AssistLevel,        new DataInfo { MSGName = "MC_CFG_AssistLevel",        MSGID = "0x27F",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "5",        Unit= string.Empty, AccessType= "RW" }},
        /* 230 */	{ MessagesId.MC_CFG_SmartAssist,        new DataInfo { MSGName = "MC_CFG_SmartAssist",        MSGID = "0x280",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "3",        Unit= string.Empty, AccessType= "RW" }},
        /* 231 */	{ MessagesId.MC_MNT_AssistRatioRt,      new DataInfo { MSGName = "MC_MNT_AssistRatioRt",      MSGID = "0x281",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "0.1",       Min = "0",        Max = "6",        Unit= string.Empty, AccessType= "RO" }},
        /* 232 */	{ MessagesId.MC_MNT_SpeedLimitFactor_PCT,       new DataInfo { MSGName = "MC_MNT_SpeedLimitFactor_PCT",       MSGID = "0x282",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "100",      Unit= "%",        AccessType= "RO" }},
        /* 233 */	{ MessagesId.MC_CFG_SmartAvriable,      new DataInfo { MSGName = "MC_CFG_SmartAvriable",      MSGID = "0x283",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RW" }},
        /* 234 */	{ MessagesId.MC_CFG_ThrottleAlgorithmType,      new DataInfo { MSGName = "MC_CFG_ThrottleAlgorithmType",      MSGID = "0x28A",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "4",        Unit= string.Empty, AccessType= "RW" }},
        /* 235 */	{ MessagesId.MC_CFG_ThrottleInactiveSpeed_KMH,      new DataInfo { MSGName = "MC_CFG_ThrottleInactiveSpeed_KMH",      MSGID = "0x28B",      DataType = "uint16",      ByteLen = "2",        Offset = "0",     Factor = "0.1",       Min = "0",        Max = "99.9",     Unit= "KM/H",     AccessType= "RW" }},
        /* 236 */	{ MessagesId.MC_CFG_ThrottleActiveSpeed_KMH,        new DataInfo { MSGName = "MC_CFG_ThrottleActiveSpeed_KMH",        MSGID = "0x28C",      DataType = "uint16",      ByteLen = "2",        Offset = "0",     Factor = "0.1",       Min = "0",        Max = "99.9",     Unit= "KM/H",     AccessType= "RW" }},
        /* 237 */	{ MessagesId.MC_CFG_WalkAvriable,       new DataInfo { MSGName = "MC_CFG_WalkAvriable",       MSGID = "0x290",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RW" }},
        /* 238 */	{ MessagesId.MC_CFG_WalkSpeed_KMH,      new DataInfo { MSGName = "MC_CFG_WalkSpeed_KMH",      MSGID = "0x291",      DataType = "uint16",      ByteLen = "2",        Offset = "0",     Factor = "0.1",       Min = "1",        Max = "6",        Unit= "KM/H",     AccessType= "RW" }},
        /* 239 */	{ MessagesId.MC_CFG_WalkPower_W,        new DataInfo { MSGName = "MC_CFG_WalkPower_W",        MSGID = "0x292",      DataType = "uint16",      ByteLen = "2",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1000",     Unit= "W",        AccessType= "RW" }},
        /* 240 */	{ MessagesId.MC_CTL_WalkControl,        new DataInfo { MSGName = "MC_CTL_WalkControl",        MSGID = "0x293",      DataType = "uint16",      ByteLen = "2",        Offset = "0",     Factor = "1",     Min = "0",        Max = "3",        Unit= string.Empty, AccessType= "RW" }},
        /* 241 */	{ MessagesId.MC_CFG_ControllerTempLimitEnable,      new DataInfo { MSGName = "MC_CFG_ControllerTempLimitEnable",      MSGID = "0x298",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RW" }},
        /* 242 */	{ MessagesId.MC_CFG_MCHighTempWarnValue_C,      new DataInfo { MSGName = "MC_CFG_MCHighTempWarnValue_C",      MSGID = "0x299",      DataType = "uint16",      ByteLen = "2",        Offset = "0",     Factor = "0.1",       Min = "0",        Max = "200",      Unit= "℃",        AccessType= "RW" }},
        /* 243 */	{ MessagesId.MC_CFG_MCHighTempErrorValue_C,     new DataInfo { MSGName = "MC_CFG_MCHighTempErrorValue_C",     MSGID = "0x29A",      DataType = "uint16",      ByteLen = "2",        Offset = "0",     Factor = "0.1",       Min = "0",        Max = "200",      Unit= "℃",        AccessType= "RW" }},
        /* 244 */	{ MessagesId.MC_MNT_MCTempMaxMemorized_C,       new DataInfo { MSGName = "MC_MNT_MCTempMaxMemorized_C",       MSGID = "0x29B",      DataType = "uint16",      ByteLen = "2",        Offset = "-40",       Factor = "0.1",       Min = "-40",      Max = "200",      Unit= "℃",        AccessType= "RO" }},
        /* 245 */	{ MessagesId.MC_MNT_MCTempValue_C,      new DataInfo { MSGName = "MC_MNT_MCTempValue_C",      MSGID = "0x29C",      DataType = "uint16",      ByteLen = "2",        Offset = "-40",       Factor = "0.1",       Min = "-40",      Max = "200",      Unit= "℃",        AccessType= "RO" }},
        /* 246 */	{ MessagesId.MC_MNT_ControllerTempLimitFactor_PCT,      new DataInfo { MSGName = "MC_MNT_ControllerTempLimitFactor_PCT",      MSGID = "0x29D",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "100",      Unit= "%",        AccessType= "RO" }},
        /* 247 */	{ MessagesId.MC_CFG_MotorTempLimitEnable,       new DataInfo { MSGName = "MC_CFG_MotorTempLimitEnable",       MSGID = "0x29E",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RW" }},
        /* 248 */	{ MessagesId.MC_CFG_MotorHighTempWarnValue_C,       new DataInfo { MSGName = "MC_CFG_MotorHighTempWarnValue_C",       MSGID = "0x29F",      DataType = "uint16",      ByteLen = "2",        Offset = "0",     Factor = "0.1",       Min = "0",        Max = "200",      Unit= "℃",        AccessType= "RW" }},
        /* 249 */	{ MessagesId.MC_CFG_MotorHighTempErrorValue_C,      new DataInfo { MSGName = "MC_CFG_MotorHighTempErrorValue_C",      MSGID = "0x2A0",      DataType = "uint16",      ByteLen = "2",        Offset = "0",     Factor = "0.1",       Min = "0",        Max = "200",      Unit= "℃",        AccessType= "RW" }},
        /* 250 */	{ MessagesId.MC_MNT_MotorTempMaxMemorized_C,        new DataInfo { MSGName = "MC_MNT_MotorTempMaxMemorized_C",        MSGID = "0x2A1",      DataType = "uint16",      ByteLen = "2",        Offset = "-40",       Factor = "0.1",       Min = "-40",      Max = "200",      Unit= "℃",        AccessType= "RO" }},
        /* 251 */	{ MessagesId.MC_MNT_MotorTempValue_C,       new DataInfo { MSGName = "MC_MNT_MotorTempValue_C",       MSGID = "0x2A3",      DataType = "uint16",      ByteLen = "2",        Offset = "-40",       Factor = "0.1",       Min = "-40",      Max = "200",      Unit= "℃",        AccessType= "RO" }},
        /* 252 */	{ MessagesId.MC_MNT_MotorTempLimitFactor_PCT,       new DataInfo { MSGName = "MC_MNT_MotorTempLimitFactor_PCT",       MSGID = "0x2A2",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "100",      Unit= "%",        AccessType= "RO" }},
        /* 253 */	{ MessagesId.MC_CFG_MotorStallProtectEnable,        new DataInfo { MSGName = "MC_CFG_MotorStallProtectEnable",        MSGID = "0x2A4",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RW" }},
        /* 254 */	{ MessagesId.MC_MNT_MotorStallLimitFactor_PCT,      new DataInfo { MSGName = "MC_MNT_MotorStallLimitFactor_PCT",      MSGID = "0x2A5",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "100",      Unit= "%",        AccessType= "RO" }},
        /* 255 */	{ MessagesId.MC_CFG_LowBatDecreaseAssist_mAH,       new DataInfo { MSGName = "MC_CFG_LowBatDecreaseAssist_mAH",       MSGID = "0x2A6",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "100",       Min = "0",        Max = "10000",        Unit= "mAH",      AccessType= "RW" }},
        /* 256 */	{ MessagesId.MC_CFG_LowBatStopAssist_mAH,       new DataInfo { MSGName = "MC_CFG_LowBatStopAssist_mAH",       MSGID = "0x2A7",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "100",       Min = "0",        Max = "10000",        Unit= "mAH",      AccessType= "RW" }},
        /* 257 */	{ MessagesId.MC_MNT_MotorLowBatLimitFactor_PCT,     new DataInfo { MSGName = "MC_MNT_MotorLowBatLimitFactor_PCT",     MSGID = "0x2A8",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "100",      Unit= "%",        AccessType= "RO" }},
        /* 258 */	{ MessagesId.MC_CFG_PhaseUnbalanceProtectEnable,        new DataInfo { MSGName = "MC_CFG_PhaseUnbalanceProtectEnable",        MSGID = "0x2A9",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RW" }},
        /* 259 */	{ MessagesId.MC_CFG_LossPhaseProtectEnable,     new DataInfo { MSGName = "MC_CFG_LossPhaseProtectEnable",     MSGID = "0x2AA",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RW" }},
        /* 260 */	{ MessagesId.MC_MNT_MotorProtectionFactor_PCT,      new DataInfo { MSGName = "MC_MNT_MotorProtectionFactor_PCT",      MSGID = "0x2AB",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "100",      Unit= "%",        AccessType= "RO" }},
        /* 261 */	{ MessagesId.ENGR_CTL_SetDigitIO,       new DataInfo { MSGName = "ENGR_CTL_SetDigitIO",       MSGID = "0x780",      DataType = "hex",     ByteLen = "8",        Offset = "0",     Factor = "1",     Min = "0",        Max = "-",        Unit= string.Empty, AccessType= "RW" }},
        /* 262 */	{ MessagesId.ENGR_MNT_ReadDigitIO,      new DataInfo { MSGName = "ENGR_MNT_ReadDigitIO",      MSGID = "0x781",      DataType = "hex",     ByteLen = "8",        Offset = "0",     Factor = "1",     Min = "0",        Max = "-",        Unit= string.Empty, AccessType= "RO" }},
        /* 263 */	{ MessagesId.ENGR_CTL_SetPWM,       new DataInfo { MSGName = "ENGR_CTL_SetPWM",       MSGID = "0x782",      DataType = "hex",     ByteLen = "8",        Offset = "0",     Factor = "1",     Min = "0",        Max = "-",        Unit= string.Empty, AccessType= "RW" }},
        /* 264 */	{ MessagesId.ENGR_MNT_ReadAD,       new DataInfo { MSGName = "ENGR_MNT_ReadAD",       MSGID = "0x783",      DataType = "hex",     ByteLen = "8",        Offset = "0",     Factor = "1",     Min = "0",        Max = "-",        Unit= string.Empty, AccessType= "RO" }},
        /* 265 */	{ MessagesId.ENGR_MNT_ReadCap,      new DataInfo { MSGName = "ENGR_MNT_ReadCap",      MSGID = "0x784",      DataType = "hex",     ByteLen = "8",        Offset = "0",     Factor = "1",     Min = "0",        Max = "-",        Unit= string.Empty, AccessType= "RO" }},
        /* 266 */	{ MessagesId.ENGR_MNT_ReadTimer,        new DataInfo { MSGName = "ENGR_MNT_ReadTimer",        MSGID = "0x785",      DataType = "hex",     ByteLen = "8",        Offset = "0",     Factor = "1",     Min = "0",        Max = "-",        Unit= string.Empty, AccessType= "RO" }},
        /* 267 */	{ MessagesId.ENGR_MNT_WriteMemoryByAddr,        new DataInfo { MSGName = "ENGR_MNT_WriteMemoryByAddr",        MSGID = "0x786",      DataType = "hex",     ByteLen = "8",        Offset = "0",     Factor = "1",     Min = "0",        Max = "-",        Unit= string.Empty, AccessType= "RW" }},
        /* 268 */	{ MessagesId.ENGR_MNT_ReadMemoryByAddr,     new DataInfo { MSGName = "ENGR_MNT_ReadMemoryByAddr",     MSGID = "0x787",      DataType = "hex",     ByteLen = "8",        Offset = "0",     Factor = "1",     Min = "0",        Max = "-",        Unit= string.Empty, AccessType= "RO" }},
        /* 269 */	{ MessagesId.ENGR_CTL_TestCommand,      new DataInfo { MSGName = "ENGR_CTL_TestCommand",      MSGID = "0x790",      DataType = "hex",     ByteLen = "8",        Offset = "0",     Factor = "1",     Min = "0",        Max = "65535",        Unit= string.Empty, AccessType= "RW" }},
        /* 270 */	{ MessagesId.ENGR_MNT_Monitor0_1,       new DataInfo { MSGName = "ENGR_MNT_Monitor0_1",       MSGID = "0x791",      DataType = "hex",     ByteLen = "8",        Offset = "0",     Factor = "1",     Min = "0",        Max = "65535",        Unit= string.Empty, AccessType= "RO" }},
        /* 271 */	{ MessagesId.ENGR_MNT_Monitor2_3,       new DataInfo { MSGName = "ENGR_MNT_Monitor2_3",       MSGID = "0x792",      DataType = "hex",     ByteLen = "8",        Offset = "0",     Factor = "1",     Min = "0",        Max = "65535",        Unit= string.Empty, AccessType= "RO" }},
        /* 272 */	{ MessagesId.ENGR_MNT_Monitor4_5,       new DataInfo { MSGName = "ENGR_MNT_Monitor4_5",       MSGID = "0x793",      DataType = "hex",     ByteLen = "8",        Offset = "0",     Factor = "1",     Min = "0",        Max = "65535",        Unit= string.Empty, AccessType= "RO" }},
        /* 273 */	{ MessagesId.ENGR_MNT_Monitor6_7,       new DataInfo { MSGName = "ENGR_MNT_Monitor6_7",       MSGID = "0x794",      DataType = "hex",     ByteLen = "8",        Offset = "0",     Factor = "1",     Min = "0",        Max = "65535",        Unit= string.Empty, AccessType= "RO" }},
        /* 274 */	{ MessagesId.ENGR_MNT_Monitor8_9,       new DataInfo { MSGName = "ENGR_MNT_Monitor8_9",       MSGID = "0x795",      DataType = "hex",     ByteLen = "8",        Offset = "0",     Factor = "1",     Min = "0",        Max = "65535",        Unit= string.Empty, AccessType= "RO" }},
        /* 275 */	{ MessagesId.ENGR_MNT_Monitor10_11,     new DataInfo { MSGName = "ENGR_MNT_Monitor10_11",     MSGID = "0x796",      DataType = "hex",     ByteLen = "8",        Offset = "0",     Factor = "1",     Min = "0",        Max = "65535",        Unit= string.Empty, AccessType= "RO" }},
        /* 276 */	{ MessagesId.ENGR_MNT_Monitor12_13,     new DataInfo { MSGName = "ENGR_MNT_Monitor12_13",     MSGID = "0x797",      DataType = "hex",     ByteLen = "8",        Offset = "0",     Factor = "1",     Min = "0",        Max = "65535",        Unit= string.Empty, AccessType= "RO" }},
        /* 277 */	{ MessagesId.ENGR_MNT_Monitor14_15,     new DataInfo { MSGName = "ENGR_MNT_Monitor14_15",     MSGID = "0x798",      DataType = "hex",     ByteLen = "8",        Offset = "0",     Factor = "1",     Min = "0",        Max = "65535",        Unit= string.Empty, AccessType= "RO" }},
        /* 278 */	{ MessagesId.ENGR_MNT_MonitorName0,     new DataInfo { MSGName = "ENGR_MNT_MonitorName0",     MSGID = "0x7B0",      DataType = "string",      ByteLen = "8",        Offset = "0",     Factor = "0",     Min = "0",        Max = "0",        Unit= string.Empty, AccessType= "RO" }},
        /* 279 */	{ MessagesId.ENGR_MNT_MonitorName1,     new DataInfo { MSGName = "ENGR_MNT_MonitorName1",     MSGID = "0x7B1",      DataType = "string",      ByteLen = "8",        Offset = "0",     Factor = "0",     Min = "0",        Max = "0",        Unit= string.Empty, AccessType= "RO" }},
        /* 280 */	{ MessagesId.ENGR_MNT_MonitorName2,     new DataInfo { MSGName = "ENGR_MNT_MonitorName2",     MSGID = "0x7B2",      DataType = "string",      ByteLen = "8",        Offset = "0",     Factor = "0",     Min = "0",        Max = "0",        Unit= string.Empty, AccessType= "RO" }},
        /* 281 */	{ MessagesId.ENGR_MNT_MonitorName3,     new DataInfo { MSGName = "ENGR_MNT_MonitorName3",     MSGID = "0x7B3",      DataType = "string",      ByteLen = "8",        Offset = "0",     Factor = "0",     Min = "0",        Max = "0",        Unit= string.Empty, AccessType= "RO" }},
        /* 282 */	{ MessagesId.ENGR_MNT_MonitorName4,     new DataInfo { MSGName = "ENGR_MNT_MonitorName4",     MSGID = "0x7B4",      DataType = "string",      ByteLen = "8",        Offset = "0",     Factor = "0",     Min = "0",        Max = "0",        Unit= string.Empty, AccessType= "RO" }},
        /* 283 */	{ MessagesId.ENGR_MNT_MonitorName5,     new DataInfo { MSGName = "ENGR_MNT_MonitorName5",     MSGID = "0x7B5",      DataType = "string",      ByteLen = "8",        Offset = "0",     Factor = "0",     Min = "0",        Max = "0",        Unit= string.Empty, AccessType= "RO" }},
        /* 284 */	{ MessagesId.ENGR_MNT_MonitorName6,     new DataInfo { MSGName = "ENGR_MNT_MonitorName6",     MSGID = "0x7B6",      DataType = "string",      ByteLen = "8",        Offset = "0",     Factor = "0",     Min = "0",        Max = "0",        Unit= string.Empty, AccessType= "RO" }},
        /* 285 */	{ MessagesId.ENGR_MNT_MonitorName7,     new DataInfo { MSGName = "ENGR_MNT_MonitorName7",     MSGID = "0x7B7",      DataType = "string",      ByteLen = "8",        Offset = "0",     Factor = "0",     Min = "0",        Max = "0",        Unit= string.Empty, AccessType= "RO" }},
        /* 286 */	{ MessagesId.ENGR_MNT_MonitorName8,     new DataInfo { MSGName = "ENGR_MNT_MonitorName8",     MSGID = "0x7B8",      DataType = "string",      ByteLen = "8",        Offset = "0",     Factor = "0",     Min = "0",        Max = "0",        Unit= string.Empty, AccessType= "RO" }},
        /* 287 */	{ MessagesId.ENGR_MNT_MonitorName9,     new DataInfo { MSGName = "ENGR_MNT_MonitorName9",     MSGID = "0x7B9",      DataType = "string",      ByteLen = "8",        Offset = "0",     Factor = "0",     Min = "0",        Max = "0",        Unit= string.Empty, AccessType= "RO" }},
        /* 288 */	{ MessagesId.ENGR_MNT_MonitorName10,        new DataInfo { MSGName = "ENGR_MNT_MonitorName10",        MSGID = "0x7BA",      DataType = "string",      ByteLen = "8",        Offset = "0",     Factor = "0",     Min = "0",        Max = "0",        Unit= string.Empty, AccessType= "RO" }},
        /* 289 */	{ MessagesId.ENGR_MNT_MonitorName11,        new DataInfo { MSGName = "ENGR_MNT_MonitorName11",        MSGID = "0x7BB",      DataType = "string",      ByteLen = "8",        Offset = "0",     Factor = "0",     Min = "0",        Max = "0",        Unit= string.Empty, AccessType= "RO" }},
        /* 290 */	{ MessagesId.ENGR_MNT_MonitorName12,        new DataInfo { MSGName = "ENGR_MNT_MonitorName12",        MSGID = "0x7BC",      DataType = "string",      ByteLen = "8",        Offset = "0",     Factor = "0",     Min = "0",        Max = "0",        Unit= string.Empty, AccessType= "RO" }},
        /* 291 */	{ MessagesId.ENGR_MNT_MonitorName13,        new DataInfo { MSGName = "ENGR_MNT_MonitorName13",        MSGID = "0x7BD",      DataType = "string",      ByteLen = "8",        Offset = "0",     Factor = "0",     Min = "0",        Max = "0",        Unit= string.Empty, AccessType= "RO" }},
        /* 292 */	{ MessagesId.ENGR_MNT_MonitorName14,        new DataInfo { MSGName = "ENGR_MNT_MonitorName14",        MSGID = "0x7BE",      DataType = "string",      ByteLen = "8",        Offset = "0",     Factor = "0",     Min = "0",        Max = "0",        Unit= string.Empty, AccessType= "RO" }},
        /* 293 */	{ MessagesId.ENGR_MNT_MonitorName15,        new DataInfo { MSGName = "ENGR_MNT_MonitorName15",        MSGID = "0x7BF",      DataType = "string",      ByteLen = "8",        Offset = "0",     Factor = "0",     Min = "0",        Max = "0",        Unit= string.Empty, AccessType= "RO" }},
        /* 294 */	{ MessagesId.MFG_MNT_SensorParam,       new DataInfo { MSGName = "MFG_MNT_SensorParam",       MSGID = "0x7A0",      DataType = "hex",     ByteLen = "8",        Offset = "0",     Factor = "1",     Min = "0",        Max = "0",        Unit= string.Empty, AccessType= "RO" }},
        /* 295 */	{ MessagesId.MFG_MNT_TempParam,     new DataInfo { MSGName = "MFG_MNT_TempParam",     MSGID = "0x7A1",      DataType = "hex",     ByteLen = "8",        Offset = "0",     Factor = "1",     Min = "0",        Max = "0",        Unit= string.Empty, AccessType= "RO" }},
        /* 296 */	{ MessagesId.MFG_MNT_MotorParam,        new DataInfo { MSGName = "MFG_MNT_MotorParam",        MSGID = "0x7A2",      DataType = "hex",     ByteLen = "8",        Offset = "0",     Factor = "1",     Min = "0",        Max = "0",        Unit= string.Empty, AccessType= "RO" }},
        /* 297 */	{ MessagesId.MFG_CTL_MotorControl,      new DataInfo { MSGName = "MFG_CTL_MotorControl",      MSGID = "0x7A3",      DataType = "hex",     ByteLen = "8",        Offset = "0",     Factor = "1",     Min = "0",        Max = "0",        Unit= string.Empty, AccessType= "RW" }},
        /* 298 */	{ MessagesId.DBX_CTL_SystemPowerControl,        new DataInfo { MSGName = "DBX_CTL_SystemPowerControl",        MSGID = "0x740",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RW" }},
        /* 299 */	{ MessagesId.DBX_CTL_CANTerminalResistSel,      new DataInfo { MSGName = "DBX_CTL_CANTerminalResistSel",      MSGID = "0x741",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "3",        Unit= string.Empty, AccessType= "RW" }},
        /* 300 */	{ MessagesId.DBX_CTL_SetWakeUp,     new DataInfo { MSGName = "DBX_CTL_SetWakeUp",     MSGID = "0x742",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RW" }},
        /* 301 */	{ MessagesId.DBX_MNT_SystemVoltage_V,       new DataInfo { MSGName = "DBX_MNT_SystemVoltage_V",       MSGID = "0x743",      DataType = "uint16",      ByteLen = "2",        Offset = "0",     Factor = "0.01",      Min = "0",        Max = "100",      Unit= "V",        AccessType= "RO" }},
        /* 302 */	{ MessagesId.DBX_CTL_CommModeControl,       new DataInfo { MSGName = "DBX_CTL_CommModeControl",       MSGID = "0x744",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "2",        Unit= string.Empty, AccessType= "RW" }},
        /* 303 */	{ MessagesId.BMS_MNT_BatteryStatus,     new DataInfo { MSGName = "BMS_MNT_BatteryStatus",     MSGID = "0x300",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "4",        Unit= string.Empty, AccessType= "RO" }},
        /* 304 */	{ MessagesId.BMS_MNT_BatteryHealthDegree,       new DataInfo { MSGName = "BMS_MNT_BatteryHealthDegree",       MSGID = "0x301",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "100",      Unit= "%",        AccessType= "RO" }},
        /* 305 */	{ MessagesId.BMS_MNT_BatteryVoltage_V,      new DataInfo { MSGName = "BMS_MNT_BatteryVoltage_V",      MSGID = "0x302",      DataType = "uint16",      ByteLen = "2",        Offset = "0",     Factor = "0.01",      Min = "0",        Max = "100",      Unit= "V",        AccessType= "RO" }},
        /* 306 */	{ MessagesId.BMS_CFG_NominalVoltage_V,      new DataInfo { MSGName = "BMS_CFG_NominalVoltage_V",      MSGID = "0x303",      DataType = "uint16",      ByteLen = "2",        Offset = "0",     Factor = "0.01",      Min = "0",        Max = "100",      Unit= "V",        AccessType= "RO" }},
        /* 307 */	{ MessagesId.BMS_MNT_BatteryCurrent_A,      new DataInfo { MSGName = "BMS_MNT_BatteryCurrent_A",      MSGID = "0x304",      DataType = "int16",       ByteLen = "2",        Offset = "0",     Factor = "0.01",      Min = "-50",      Max = "50",       Unit= "A",        AccessType= "RO" }},
        /* 308 */	{ MessagesId.BMS_MNT_LeftCapacity_mAH,      new DataInfo { MSGName = "BMS_MNT_LeftCapacity_mAH",      MSGID = "0x305",      DataType = "uint16",      ByteLen = "2",        Offset = "0",     Factor = "1",     Min = "0",        Max = "65000",        Unit= "mAh",      AccessType= "RO" }},
        /* 309 */	{ MessagesId.BMS_MNT_FullCapacity_mAH,      new DataInfo { MSGName = "BMS_MNT_FullCapacity_mAH",      MSGID = "0x306",      DataType = "uint16",      ByteLen = "2",        Offset = "0",     Factor = "1",     Min = "0",        Max = "65000",        Unit= "mAh",      AccessType= "RO" }},
        /* 310 */	{ MessagesId.BMS_MNT_DesignCapacity_mAH,        new DataInfo { MSGName = "BMS_MNT_DesignCapacity_mAH",        MSGID = "0x307",      DataType = "uint16",      ByteLen = "2",        Offset = "0",     Factor = "1",     Min = "0",        Max = "65000",        Unit= "mAh",      AccessType= "RO" }},
        /* 311 */	{ MessagesId.BMS_MNT_BatterySoc_Pct,        new DataInfo { MSGName = "BMS_MNT_BatterySoc_Pct",        MSGID = "0x308",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "100",      Unit= "%",        AccessType= "RO" }},
        /* 312 */	{ MessagesId.BMS_MNT_BatteryCycleCount,     new DataInfo { MSGName = "BMS_MNT_BatteryCycleCount",     MSGID = "0x309",      DataType = "uint16",      ByteLen = "2",        Offset = "0",     Factor = "1",     Min = "0",        Max = "65535",        Unit= "Cycles",       AccessType= "RO" }},
        /* 313 */	{ MessagesId.BMS_MNT_LastChargeTimeInterv_H,        new DataInfo { MSGName = "BMS_MNT_LastChargeTimeInterv_H",        MSGID = "0x310",      DataType = "uint16",      ByteLen = "2",        Offset = "0",     Factor = "1",     Min = "0",        Max = "65535",        Unit= "Hours",        AccessType= "RO" }},
        /* 314 */	{ MessagesId.BMS_MNT_MaxContinusDischargeCurrent_A,     new DataInfo { MSGName = "BMS_MNT_MaxContinusDischargeCurrent_A",     MSGID = "0x311",      DataType = "uint16",      ByteLen = "2",        Offset = "0",     Factor = "0.01",      Min = "0",        Max = "50",       Unit= "A",        AccessType= "RO" }},
        /* 315 */	{ MessagesId.BMS_MNT_MaxChargeCurrent_A,        new DataInfo { MSGName = "BMS_MNT_MaxChargeCurrent_A",        MSGID = "0x312",      DataType = "uint16",      ByteLen = "2",        Offset = "0",     Factor = "0.01",      Min = "0",        Max = "50",       Unit= "A",        AccessType= "RO" }},
        /* 316 */	{ MessagesId.BMS_MNT_BatteryMaxCellTemp_C,      new DataInfo { MSGName = "BMS_MNT_BatteryMaxCellTemp_C",      MSGID = "0x314",      DataType = "uint16",      ByteLen = "2",        Offset = "-40",       Factor = "0.1",       Min = "0",        Max = "1000",     Unit= "℃",        AccessType= "RO" }},
        /* 317 */	{ MessagesId.BMS_MNT_BatteryMinCellTemp_C,      new DataInfo { MSGName = "BMS_MNT_BatteryMinCellTemp_C",      MSGID = "0x315",      DataType = "uint16",      ByteLen = "2",        Offset = "-40",       Factor = "0.1",       Min = "0",        Max = "1000",     Unit= "℃",        AccessType= "RO" }},
        /* 318 */	{ MessagesId.BMS_MNT_ChargeMosTemp_C,       new DataInfo { MSGName = "BMS_MNT_ChargeMosTemp_C",       MSGID = "0x316",      DataType = "uint16",      ByteLen = "2",        Offset = "-40",       Factor = "0.1",       Min = "0",        Max = "1000",     Unit= "℃",        AccessType= "RO" }},
        /* 319 */	{ MessagesId.BMS_MNT_DischargeMosTemp_C,        new DataInfo { MSGName = "BMS_MNT_DischargeMosTemp_C",        MSGID = "0x317",      DataType = "uint16",      ByteLen = "2",        Offset = "-40",       Factor = "0.1",       Min = "0",        Max = "1000",     Unit= "℃",        AccessType= "RO" }},
        /* 320 */	{ MessagesId.BMS_MNT_ChargeOverTempProtect_C,       new DataInfo { MSGName = "BMS_MNT_ChargeOverTempProtect_C",       MSGID = "0x318",      DataType = "uint16",      ByteLen = "2",        Offset = "-40",       Factor = "0.1",       Min = "0",        Max = "1000",     Unit= "℃",        AccessType= "RO" }},
        /* 321 */	{ MessagesId.BMS_MNT_ChargeLowTempProtect_C,        new DataInfo { MSGName = "BMS_MNT_ChargeLowTempProtect_C",        MSGID = "0x319",      DataType = "uint16",      ByteLen = "2",        Offset = "-40",       Factor = "0.1",       Min = "0",        Max = "1000",     Unit= "℃",        AccessType= "RO" }},
        /* 322 */	{ MessagesId.BMS_MNT_DischargeOverTempProtect_C,        new DataInfo { MSGName = "BMS_MNT_DischargeOverTempProtect_C",        MSGID = "0x320",      DataType = "uint16",      ByteLen = "2",        Offset = "-40",       Factor = "0.1",       Min = "0",        Max = "1000",     Unit= "℃",        AccessType= "RO" }},
        /* 323 */	{ MessagesId.BMS_MNT_DischargeLowTempProtect_C,     new DataInfo { MSGName = "BMS_MNT_DischargeLowTempProtect_C",     MSGID = "0x321",      DataType = "uint16",      ByteLen = "2",        Offset = "-40",       Factor = "0.1",       Min = "0",        Max = "1000",     Unit= "℃",        AccessType= "RO" }},
        /* 324 */	{ MessagesId.BMS_MNT_ChargeMosStatus,       new DataInfo { MSGName = "BMS_MNT_ChargeMosStatus",       MSGID = "0x322",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RO" }},
        /* 325 */	{ MessagesId.BMS_MNT_DischargeMosStatus,        new DataInfo { MSGName = "BMS_MNT_DischargeMosStatus",        MSGID = "0x323",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RO" }},
        /* 326 */	{ MessagesId.BMS_MNT_ChargerConnection,     new DataInfo { MSGName = "BMS_MNT_ChargerConnection",     MSGID = "0x324",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "1",        Unit= string.Empty, AccessType= "RO" }},
        /* 327 */	{ MessagesId.BMS_MNT_CellLowVoltageProtect_mV,      new DataInfo { MSGName = "BMS_MNT_CellLowVoltageProtect_mV",      MSGID = "0x325",      DataType = "uint16",      ByteLen = "2",        Offset = "0",     Factor = "1",     Min = "0",        Max = "4500",     Unit= "mV",       AccessType= "RO" }},
        /* 328 */	{ MessagesId.BMS_MNT_CellVoltage_1_4_mV,        new DataInfo { MSGName = "BMS_MNT_CellVoltage_1_4_mV",        MSGID = "0x326",      DataType = "hex",     ByteLen = "8",        Offset = "0",     Factor = "1",     Min = "0",        Max = "4500",     Unit= "mV",       AccessType= "RO" }},
        /* 329 */	{ MessagesId.BMS_MNT_CellVoltage_5_8_mV,        new DataInfo { MSGName = "BMS_MNT_CellVoltage_5_8_mV",        MSGID = "0x327",      DataType = "hex",     ByteLen = "8",        Offset = "0",     Factor = "1",     Min = "0",        Max = "4500",     Unit= "mV",       AccessType= "RO" }},
        /* 330 */	{ MessagesId.BMS_MNT_CellVoltage_9_12_mV,       new DataInfo { MSGName = "BMS_MNT_CellVoltage_9_12_mV",       MSGID = "0x328",      DataType = "hex",     ByteLen = "8",        Offset = "0",     Factor = "1",     Min = "0",        Max = "4500",     Unit= "mV",       AccessType= "RO" }},
        /* 331 */	{ MessagesId.BMS_MNT_CellVoltage_13_16_mV,      new DataInfo { MSGName = "BMS_MNT_CellVoltage_13_16_mV",      MSGID = "0x329",      DataType = "hex",     ByteLen = "8",        Offset = "0",     Factor = "1",     Min = "0",        Max = "4500",     Unit= "mV",       AccessType= "RO" }},
        /* 332 */	{ MessagesId.BMS_MNT_BatteryMaxCellVoltage_V,       new DataInfo { MSGName = "BMS_MNT_BatteryMaxCellVoltage_V",       MSGID = "0x330",      DataType = "uint16",      ByteLen = "2",        Offset = "0",     Factor = "1",     Min = "0",        Max = "4500",     Unit= "mV",       AccessType= "RO" }},
        /* 333 */	{ MessagesId.BMS_MNT_BatteryMinCellVoltage_V,       new DataInfo { MSGName = "BMS_MNT_BatteryMinCellVoltage_V",       MSGID = "0x331",      DataType = "uint16",      ByteLen = "2",        Offset = "0",     Factor = "1",     Min = "0",        Max = "4500",     Unit= "mV",       AccessType= "RO" }},
        /* 334 */	{ MessagesId.BMS_MNT_MaxCellDifferVoltage_V,        new DataInfo { MSGName = "BMS_MNT_MaxCellDifferVoltage_V",        MSGID = "0x332",      DataType = "uint16",      ByteLen = "2",        Offset = "0",     Factor = "1",     Min = "0",        Max = "4500",     Unit= "mV",       AccessType= "RO" }},
        /* 335 */	{ MessagesId.BMS_MNT_CellTemp1_C,       new DataInfo { MSGName = "BMS_MNT_CellTemp1_C",       MSGID = "0x333",      DataType = "uint16",      ByteLen = "2",        Offset = "-40",       Factor = "0.1",       Min = "0",        Max = "1000",     Unit= "℃",        AccessType= "RO" }},
        /* 336 */	{ MessagesId.BMS_MNT_CellTemp2_C,       new DataInfo { MSGName = "BMS_MNT_CellTemp2_C",       MSGID = "0x334",      DataType = "uint16",      ByteLen = "2",        Offset = "-40",       Factor = "0.1",       Min = "0",        Max = "1000",     Unit= "℃",        AccessType= "RO" }},
        /* 337 */	{ MessagesId.BMS_MNT_CellTemp3_C,       new DataInfo { MSGName = "BMS_MNT_CellTemp3_C",       MSGID = "0x335",      DataType = "uint16",      ByteLen = "2",        Offset = "-40",       Factor = "0.1",       Min = "0",        Max = "1000",     Unit= "℃",        AccessType= "RO" }},
        /* 338 */	{ MessagesId.BMS_MNT_CellsInSeries,     new DataInfo { MSGName = "BMS_MNT_CellsInSeries",     MSGID = "0x336",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "16",       Unit= string.Empty, AccessType= "RO" }},
        /* 339 */	{ MessagesId.BMS_MNT_CellsInParallel,       new DataInfo { MSGName = "BMS_MNT_CellsInParallel",       MSGID = "0x337",      DataType = "uint8",       ByteLen = "1",        Offset = "0",     Factor = "1",     Min = "0",        Max = "10",       Unit= string.Empty, AccessType= "RO" }},
        /* 340 */	{ MessagesId.BMS_MNT_RealTimeClock,     new DataInfo { MSGName = "BMS_MNT_RealTimeClock",     MSGID = "0x338",      DataType = "hex",     ByteLen = "8",        Offset = "0",     Factor = "1",     Min = "-",        Max = "-",        Unit= string.Empty, AccessType= "RO" }},
        /* 341 */	{ MessagesId.BMS_MNT_BMSModel,      new DataInfo { MSGName = "BMS_MNT_BMSModel",      MSGID = "0x339",      DataType = "string",      ByteLen = "16",       Offset = "0",     Factor = "1",     Min = "-",        Max = "-",        Unit= string.Empty, AccessType= "RO" }},
        /* 342 */	{ MessagesId.BMS_MNT_CellModel,     new DataInfo { MSGName = "BMS_MNT_CellModel",     MSGID = "0x340",      DataType = "string",      ByteLen = "16",       Offset = "0",     Factor = "1",     Min = "-",        Max = "-",        Unit= string.Empty, AccessType= "RO" }},
        /* 343 */	{ MessagesId.BMS_MNT_Log,       new DataInfo { MSGName = "BMS_MNT_Log",       MSGID = "0x341",      DataType = "hex",     ByteLen = "8",        Offset = "0",     Factor = "1",     Min = "-",        Max = "-",        Unit= string.Empty, AccessType= "RO" }}
        };
    }

    public class MessageCollection
    {
        public Dictionary<string, DataInfo> Messages { get; set; } = new Dictionary<string, DataInfo>();
    }


    //报文表格清单
    public class MessageList : INotifyPropertyChanged
    {
        private int _rowNumber;
        private string _iD;
        private int _dLC;
        private string _dATA;

        public int RowNumber
        {
            get { return _rowNumber; }
            set
            {
                _rowNumber = value;
                OnPropertyChanged("RowNumber");
            }
        }
        public string ID
        {
            get { return _iD; }
            set
            {
                _iD = value;
                OnPropertyChanged("ID");
            }
        }
        public int DLC
        {
            get { return _dLC; }
            set
            {
                _dLC = value;
                OnPropertyChanged("DLC");
            }
        }


        public string DATA { get; set; }
        public string OFFSET { get; set; }
        public int FECTOR { get; set; }
        public string RESPONSE { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string variable)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(variable));
        }

    }

    public class FlagAndStatus
    {
        public bool isClinked;//按钮是否被点击
    }

    public class Date
    {
        public static uint TOOL_ID = 0x15;
        public static uint SENDCOUNT = 100;
        public static uint SCANNINCOUNT = 10;
        public static uint SPACKFIRSTFRAMETIME = 50;
        public static uint SEND_INTERVAL_TIME = 4;
        public static uint WAITFORCOMPLETIONTIME = 500;//0.5s

        public uint TIME_DELAY = 150;


        public enum Upgrade
        {
            SNone = 0xFF,
            SWakeUp = 0,//发送WakeUp信号
            SSessionControl,//编程会话
            SCommunicationSilentl,//通讯静默
            SBootloaderVersion,//Boot版本
            SHardwareVersion,//硬件版本
            SReadSecurityAccess,//读取SEEK
            SSecurityAccess,//安全访问
            SEresaCmd,//发送擦除命令
            SReadMaxFrameSize,//读取最大报文长度
            SSendFirmwareParamete,//发生升级文件大小
            SSendFirmwareTransferParameter,//发送每帧报文最大长度和报文数量
            SSendFirmwareTransmission,//发送升级固件文件
            SSendFirmwareCRC,//发送升级固件文件CRC
            SReadFirmwareVersion,//读取固件版本
            SDisableCommunicationSilentl,//取得通讯静默
            SDisableWakeUp,//取消WakeUp下拉
            SUpdateFail,//固件升级失败
        }
        public enum SendStep
        {
            SNone = 0,
            First = 1,
            Second,
            Third,
            Fourth,
            Fifth,
            Sixth,
            Seventh,
            Eight
        }



        public enum DownloadCmd
        {
            EresaCmd = 1,//擦除命令
            MaxFrameSize,//读取最大报文长度
            FirmwareParamete,//升级文件大小
            FirmwareTransferParameter,//每帧报文最大长度和报文数量
            FirmwareCRC,//升级固件文件CRC
            Switchtoapplication,//跳转到APP
            ExitProgram,//结束编程
        }




        public struct DataPackMsg
        {
            public byte DA;
            public byte SA;
            public byte RFF;
            public uint MsgId;
            public uint Len;
            public byte[] Data;
        }

        public struct MessageContent
        {
            public DataPackMsg dataPackMsg; // 数据包

            public bool SendEnabled;        // 发送使能
            public bool PeriodSendEnabled;  // 周期发送使能

            public bool IsSent;             // 发送状态
            public bool IsReceived;         // 接收状态

        }





        public enum CmdTpye
        {
            Write = 0,//写命令
            Request,//请求数据
        }

        public enum JudgeValue
        {
            Succsess = 0,//成功
            Fail,//失败
        }


    }
}
