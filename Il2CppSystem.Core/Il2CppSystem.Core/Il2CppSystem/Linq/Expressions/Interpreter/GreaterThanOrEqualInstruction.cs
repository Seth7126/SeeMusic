using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x020001B7 RID: 439
	public class GreaterThanOrEqualInstruction : Instruction
	{
		// Token: 0x17000446 RID: 1094
		// (get) Token: 0x06000F9D RID: 3997 RVA: 0x0005A4EC File Offset: 0x000586EC
		public unsafe override int ConsumedStack
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 503578, RefRangeEnd = 503582, XrefRangeStart = 503578, XrefRangeEnd = 503582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GreaterThanOrEqualInstruction.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000447 RID: 1095
		// (get) Token: 0x06000F9E RID: 3998 RVA: 0x0005A548 File Offset: 0x00058748
		public unsafe override int ProducedStack
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 504654, RefRangeEnd = 504670, XrefRangeStart = 504654, XrefRangeEnd = 504670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GreaterThanOrEqualInstruction.NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000448 RID: 1096
		// (get) Token: 0x06000F9F RID: 3999 RVA: 0x0005A5A4 File Offset: 0x000587A4
		public unsafe override string InstructionName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 862398, XrefRangeEnd = 862400, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GreaterThanOrEqualInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000FA0 RID: 4000 RVA: 0x0005A5FC File Offset: 0x000587FC
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GreaterThanOrEqualInstruction(Object nullValue)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GreaterThanOrEqualInstruction>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(nullValue);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GreaterThanOrEqualInstruction.NativeMethodInfoPtr__ctor_Private_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000FA1 RID: 4001 RVA: 0x0005A660 File Offset: 0x00058860
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 862432, RefRangeEnd = 862434, XrefRangeStart = 862400, XrefRangeEnd = 862432, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Instruction Create(Type type, bool liftedToNull = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref liftedToNull;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GreaterThanOrEqualInstruction.NativeMethodInfoPtr_Create_Public_Static_Instruction_Type_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr3) : null;
		}

		// Token: 0x06000FA2 RID: 4002 RVA: 0x0005A6D4 File Offset: 0x000588D4
		// Note: this type is marked as 'beforefieldinit'.
		static GreaterThanOrEqualInstruction()
		{
			Il2CppClassPointerStore<GreaterThanOrEqualInstruction>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "GreaterThanOrEqualInstruction");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GreaterThanOrEqualInstruction>.NativeClassPtr);
			GreaterThanOrEqualInstruction.NativeFieldInfoPtr__nullValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GreaterThanOrEqualInstruction>.NativeClassPtr, "_nullValue");
			GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_SByte = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GreaterThanOrEqualInstruction>.NativeClassPtr, "s_SByte");
			GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_Int16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GreaterThanOrEqualInstruction>.NativeClassPtr, "s_Int16");
			GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_Char = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GreaterThanOrEqualInstruction>.NativeClassPtr, "s_Char");
			GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_Int32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GreaterThanOrEqualInstruction>.NativeClassPtr, "s_Int32");
			GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_Int64 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GreaterThanOrEqualInstruction>.NativeClassPtr, "s_Int64");
			GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_Byte = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GreaterThanOrEqualInstruction>.NativeClassPtr, "s_Byte");
			GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_UInt16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GreaterThanOrEqualInstruction>.NativeClassPtr, "s_UInt16");
			GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_UInt32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GreaterThanOrEqualInstruction>.NativeClassPtr, "s_UInt32");
			GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_UInt64 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GreaterThanOrEqualInstruction>.NativeClassPtr, "s_UInt64");
			GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_Single = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GreaterThanOrEqualInstruction>.NativeClassPtr, "s_Single");
			GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_Double = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GreaterThanOrEqualInstruction>.NativeClassPtr, "s_Double");
			GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullSByte = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GreaterThanOrEqualInstruction>.NativeClassPtr, "s_liftedToNullSByte");
			GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullInt16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GreaterThanOrEqualInstruction>.NativeClassPtr, "s_liftedToNullInt16");
			GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullChar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GreaterThanOrEqualInstruction>.NativeClassPtr, "s_liftedToNullChar");
			GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullInt32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GreaterThanOrEqualInstruction>.NativeClassPtr, "s_liftedToNullInt32");
			GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullInt64 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GreaterThanOrEqualInstruction>.NativeClassPtr, "s_liftedToNullInt64");
			GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullByte = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GreaterThanOrEqualInstruction>.NativeClassPtr, "s_liftedToNullByte");
			GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullUInt16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GreaterThanOrEqualInstruction>.NativeClassPtr, "s_liftedToNullUInt16");
			GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullUInt32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GreaterThanOrEqualInstruction>.NativeClassPtr, "s_liftedToNullUInt32");
			GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullUInt64 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GreaterThanOrEqualInstruction>.NativeClassPtr, "s_liftedToNullUInt64");
			GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullSingle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GreaterThanOrEqualInstruction>.NativeClassPtr, "s_liftedToNullSingle");
			GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullDouble = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GreaterThanOrEqualInstruction>.NativeClassPtr, "s_liftedToNullDouble");
			GreaterThanOrEqualInstruction.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GreaterThanOrEqualInstruction>.NativeClassPtr, 100665300);
			GreaterThanOrEqualInstruction.NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GreaterThanOrEqualInstruction>.NativeClassPtr, 100665301);
			GreaterThanOrEqualInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GreaterThanOrEqualInstruction>.NativeClassPtr, 100665302);
			GreaterThanOrEqualInstruction.NativeMethodInfoPtr__ctor_Private_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GreaterThanOrEqualInstruction>.NativeClassPtr, 100665303);
			GreaterThanOrEqualInstruction.NativeMethodInfoPtr_Create_Public_Static_Instruction_Type_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GreaterThanOrEqualInstruction>.NativeClassPtr, 100665304);
		}

		// Token: 0x06000FA3 RID: 4003 RVA: 0x0004AD90 File Offset: 0x00048F90
		public GreaterThanOrEqualInstruction(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700042F RID: 1071
		// (get) Token: 0x06000FA4 RID: 4004 RVA: 0x0005A934 File Offset: 0x00058B34
		// (set) Token: 0x06000FA5 RID: 4005 RVA: 0x0005A968 File Offset: 0x00058B68
		public unsafe Object _nullValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GreaterThanOrEqualInstruction.NativeFieldInfoPtr__nullValue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GreaterThanOrEqualInstruction.NativeFieldInfoPtr__nullValue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000430 RID: 1072
		// (get) Token: 0x06000FA6 RID: 4006 RVA: 0x0005A990 File Offset: 0x00058B90
		// (set) Token: 0x06000FA7 RID: 4007 RVA: 0x0005A9BB File Offset: 0x00058BBB
		public unsafe static Instruction s_SByte
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_SByte, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_SByte, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000431 RID: 1073
		// (get) Token: 0x06000FA8 RID: 4008 RVA: 0x0005A9D0 File Offset: 0x00058BD0
		// (set) Token: 0x06000FA9 RID: 4009 RVA: 0x0005A9FB File Offset: 0x00058BFB
		public unsafe static Instruction s_Int16
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_Int16, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_Int16, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x06000FAA RID: 4010 RVA: 0x0005AA10 File Offset: 0x00058C10
		// (set) Token: 0x06000FAB RID: 4011 RVA: 0x0005AA3B File Offset: 0x00058C3B
		public unsafe static Instruction s_Char
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_Char, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_Char, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000433 RID: 1075
		// (get) Token: 0x06000FAC RID: 4012 RVA: 0x0005AA50 File Offset: 0x00058C50
		// (set) Token: 0x06000FAD RID: 4013 RVA: 0x0005AA7B File Offset: 0x00058C7B
		public unsafe static Instruction s_Int32
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_Int32, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_Int32, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000434 RID: 1076
		// (get) Token: 0x06000FAE RID: 4014 RVA: 0x0005AA90 File Offset: 0x00058C90
		// (set) Token: 0x06000FAF RID: 4015 RVA: 0x0005AABB File Offset: 0x00058CBB
		public unsafe static Instruction s_Int64
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_Int64, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_Int64, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000435 RID: 1077
		// (get) Token: 0x06000FB0 RID: 4016 RVA: 0x0005AAD0 File Offset: 0x00058CD0
		// (set) Token: 0x06000FB1 RID: 4017 RVA: 0x0005AAFB File Offset: 0x00058CFB
		public unsafe static Instruction s_Byte
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_Byte, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_Byte, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000436 RID: 1078
		// (get) Token: 0x06000FB2 RID: 4018 RVA: 0x0005AB10 File Offset: 0x00058D10
		// (set) Token: 0x06000FB3 RID: 4019 RVA: 0x0005AB3B File Offset: 0x00058D3B
		public unsafe static Instruction s_UInt16
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_UInt16, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_UInt16, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000437 RID: 1079
		// (get) Token: 0x06000FB4 RID: 4020 RVA: 0x0005AB50 File Offset: 0x00058D50
		// (set) Token: 0x06000FB5 RID: 4021 RVA: 0x0005AB7B File Offset: 0x00058D7B
		public unsafe static Instruction s_UInt32
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_UInt32, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_UInt32, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000438 RID: 1080
		// (get) Token: 0x06000FB6 RID: 4022 RVA: 0x0005AB90 File Offset: 0x00058D90
		// (set) Token: 0x06000FB7 RID: 4023 RVA: 0x0005ABBB File Offset: 0x00058DBB
		public unsafe static Instruction s_UInt64
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_UInt64, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_UInt64, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000439 RID: 1081
		// (get) Token: 0x06000FB8 RID: 4024 RVA: 0x0005ABD0 File Offset: 0x00058DD0
		// (set) Token: 0x06000FB9 RID: 4025 RVA: 0x0005ABFB File Offset: 0x00058DFB
		public unsafe static Instruction s_Single
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_Single, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_Single, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700043A RID: 1082
		// (get) Token: 0x06000FBA RID: 4026 RVA: 0x0005AC10 File Offset: 0x00058E10
		// (set) Token: 0x06000FBB RID: 4027 RVA: 0x0005AC3B File Offset: 0x00058E3B
		public unsafe static Instruction s_Double
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_Double, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_Double, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700043B RID: 1083
		// (get) Token: 0x06000FBC RID: 4028 RVA: 0x0005AC50 File Offset: 0x00058E50
		// (set) Token: 0x06000FBD RID: 4029 RVA: 0x0005AC7B File Offset: 0x00058E7B
		public unsafe static Instruction s_liftedToNullSByte
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullSByte, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullSByte, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700043C RID: 1084
		// (get) Token: 0x06000FBE RID: 4030 RVA: 0x0005AC90 File Offset: 0x00058E90
		// (set) Token: 0x06000FBF RID: 4031 RVA: 0x0005ACBB File Offset: 0x00058EBB
		public unsafe static Instruction s_liftedToNullInt16
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullInt16, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullInt16, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700043D RID: 1085
		// (get) Token: 0x06000FC0 RID: 4032 RVA: 0x0005ACD0 File Offset: 0x00058ED0
		// (set) Token: 0x06000FC1 RID: 4033 RVA: 0x0005ACFB File Offset: 0x00058EFB
		public unsafe static Instruction s_liftedToNullChar
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullChar, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullChar, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700043E RID: 1086
		// (get) Token: 0x06000FC2 RID: 4034 RVA: 0x0005AD10 File Offset: 0x00058F10
		// (set) Token: 0x06000FC3 RID: 4035 RVA: 0x0005AD3B File Offset: 0x00058F3B
		public unsafe static Instruction s_liftedToNullInt32
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullInt32, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullInt32, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700043F RID: 1087
		// (get) Token: 0x06000FC4 RID: 4036 RVA: 0x0005AD50 File Offset: 0x00058F50
		// (set) Token: 0x06000FC5 RID: 4037 RVA: 0x0005AD7B File Offset: 0x00058F7B
		public unsafe static Instruction s_liftedToNullInt64
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullInt64, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullInt64, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000440 RID: 1088
		// (get) Token: 0x06000FC6 RID: 4038 RVA: 0x0005AD90 File Offset: 0x00058F90
		// (set) Token: 0x06000FC7 RID: 4039 RVA: 0x0005ADBB File Offset: 0x00058FBB
		public unsafe static Instruction s_liftedToNullByte
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullByte, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullByte, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000441 RID: 1089
		// (get) Token: 0x06000FC8 RID: 4040 RVA: 0x0005ADD0 File Offset: 0x00058FD0
		// (set) Token: 0x06000FC9 RID: 4041 RVA: 0x0005ADFB File Offset: 0x00058FFB
		public unsafe static Instruction s_liftedToNullUInt16
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullUInt16, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullUInt16, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000442 RID: 1090
		// (get) Token: 0x06000FCA RID: 4042 RVA: 0x0005AE10 File Offset: 0x00059010
		// (set) Token: 0x06000FCB RID: 4043 RVA: 0x0005AE3B File Offset: 0x0005903B
		public unsafe static Instruction s_liftedToNullUInt32
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullUInt32, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullUInt32, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000443 RID: 1091
		// (get) Token: 0x06000FCC RID: 4044 RVA: 0x0005AE50 File Offset: 0x00059050
		// (set) Token: 0x06000FCD RID: 4045 RVA: 0x0005AE7B File Offset: 0x0005907B
		public unsafe static Instruction s_liftedToNullUInt64
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullUInt64, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullUInt64, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000444 RID: 1092
		// (get) Token: 0x06000FCE RID: 4046 RVA: 0x0005AE90 File Offset: 0x00059090
		// (set) Token: 0x06000FCF RID: 4047 RVA: 0x0005AEBB File Offset: 0x000590BB
		public unsafe static Instruction s_liftedToNullSingle
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullSingle, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullSingle, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000445 RID: 1093
		// (get) Token: 0x06000FD0 RID: 4048 RVA: 0x0005AED0 File Offset: 0x000590D0
		// (set) Token: 0x06000FD1 RID: 4049 RVA: 0x0005AEFB File Offset: 0x000590FB
		public unsafe static Instruction s_liftedToNullDouble
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullDouble, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GreaterThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullDouble, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000AF4 RID: 2804
		private static readonly IntPtr NativeFieldInfoPtr__nullValue;

		// Token: 0x04000AF5 RID: 2805
		private static readonly IntPtr NativeFieldInfoPtr_s_SByte;

		// Token: 0x04000AF6 RID: 2806
		private static readonly IntPtr NativeFieldInfoPtr_s_Int16;

		// Token: 0x04000AF7 RID: 2807
		private static readonly IntPtr NativeFieldInfoPtr_s_Char;

		// Token: 0x04000AF8 RID: 2808
		private static readonly IntPtr NativeFieldInfoPtr_s_Int32;

		// Token: 0x04000AF9 RID: 2809
		private static readonly IntPtr NativeFieldInfoPtr_s_Int64;

		// Token: 0x04000AFA RID: 2810
		private static readonly IntPtr NativeFieldInfoPtr_s_Byte;

		// Token: 0x04000AFB RID: 2811
		private static readonly IntPtr NativeFieldInfoPtr_s_UInt16;

		// Token: 0x04000AFC RID: 2812
		private static readonly IntPtr NativeFieldInfoPtr_s_UInt32;

		// Token: 0x04000AFD RID: 2813
		private static readonly IntPtr NativeFieldInfoPtr_s_UInt64;

		// Token: 0x04000AFE RID: 2814
		private static readonly IntPtr NativeFieldInfoPtr_s_Single;

		// Token: 0x04000AFF RID: 2815
		private static readonly IntPtr NativeFieldInfoPtr_s_Double;

		// Token: 0x04000B00 RID: 2816
		private static readonly IntPtr NativeFieldInfoPtr_s_liftedToNullSByte;

		// Token: 0x04000B01 RID: 2817
		private static readonly IntPtr NativeFieldInfoPtr_s_liftedToNullInt16;

		// Token: 0x04000B02 RID: 2818
		private static readonly IntPtr NativeFieldInfoPtr_s_liftedToNullChar;

		// Token: 0x04000B03 RID: 2819
		private static readonly IntPtr NativeFieldInfoPtr_s_liftedToNullInt32;

		// Token: 0x04000B04 RID: 2820
		private static readonly IntPtr NativeFieldInfoPtr_s_liftedToNullInt64;

		// Token: 0x04000B05 RID: 2821
		private static readonly IntPtr NativeFieldInfoPtr_s_liftedToNullByte;

		// Token: 0x04000B06 RID: 2822
		private static readonly IntPtr NativeFieldInfoPtr_s_liftedToNullUInt16;

		// Token: 0x04000B07 RID: 2823
		private static readonly IntPtr NativeFieldInfoPtr_s_liftedToNullUInt32;

		// Token: 0x04000B08 RID: 2824
		private static readonly IntPtr NativeFieldInfoPtr_s_liftedToNullUInt64;

		// Token: 0x04000B09 RID: 2825
		private static readonly IntPtr NativeFieldInfoPtr_s_liftedToNullSingle;

		// Token: 0x04000B0A RID: 2826
		private static readonly IntPtr NativeFieldInfoPtr_s_liftedToNullDouble;

		// Token: 0x04000B0B RID: 2827
		private static readonly IntPtr NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0;

		// Token: 0x04000B0C RID: 2828
		private static readonly IntPtr NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0;

		// Token: 0x04000B0D RID: 2829
		private static readonly IntPtr NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0;

		// Token: 0x04000B0E RID: 2830
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_Object_0;

		// Token: 0x04000B0F RID: 2831
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_Instruction_Type_Boolean_0;

		// Token: 0x020001B8 RID: 440
		public sealed class GreaterThanOrEqualSByte : GreaterThanOrEqualInstruction
		{
			// Token: 0x06000FD2 RID: 4050 RVA: 0x0005AF10 File Offset: 0x00059110
			[CallerCount(194)]
			[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe GreaterThanOrEqualSByte(Object nullValue)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GreaterThanOrEqualInstruction.GreaterThanOrEqualSByte>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(nullValue);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GreaterThanOrEqualInstruction.GreaterThanOrEqualSByte.NativeMethodInfoPtr__ctor_Public_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000FD3 RID: 4051 RVA: 0x0005AF74 File Offset: 0x00059174
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 862299, XrefRangeEnd = 862308, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GreaterThanOrEqualInstruction.GreaterThanOrEqualSByte.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000FD4 RID: 4052 RVA: 0x0005AFDC File Offset: 0x000591DC
			// Note: this type is marked as 'beforefieldinit'.
			static GreaterThanOrEqualSByte()
			{
				Il2CppClassPointerStore<GreaterThanOrEqualInstruction.GreaterThanOrEqualSByte>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GreaterThanOrEqualInstruction>.NativeClassPtr, "GreaterThanOrEqualSByte");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GreaterThanOrEqualInstruction.GreaterThanOrEqualSByte>.NativeClassPtr);
				GreaterThanOrEqualInstruction.GreaterThanOrEqualSByte.NativeMethodInfoPtr__ctor_Public_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GreaterThanOrEqualInstruction.GreaterThanOrEqualSByte>.NativeClassPtr, 100665305);
				GreaterThanOrEqualInstruction.GreaterThanOrEqualSByte.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GreaterThanOrEqualInstruction.GreaterThanOrEqualSByte>.NativeClassPtr, 100665306);
			}

			// Token: 0x06000FD5 RID: 4053 RVA: 0x0005B02F File Offset: 0x0005922F
			public GreaterThanOrEqualSByte(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000B10 RID: 2832
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_0;

			// Token: 0x04000B11 RID: 2833
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;
		}

		// Token: 0x020001B9 RID: 441
		public sealed class GreaterThanOrEqualInt16 : GreaterThanOrEqualInstruction
		{
			// Token: 0x06000FD6 RID: 4054 RVA: 0x0005B038 File Offset: 0x00059238
			[CallerCount(194)]
			[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe GreaterThanOrEqualInt16(Object nullValue)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GreaterThanOrEqualInstruction.GreaterThanOrEqualInt16>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(nullValue);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GreaterThanOrEqualInstruction.GreaterThanOrEqualInt16.NativeMethodInfoPtr__ctor_Public_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000FD7 RID: 4055 RVA: 0x0005B09C File Offset: 0x0005929C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 862308, XrefRangeEnd = 862317, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GreaterThanOrEqualInstruction.GreaterThanOrEqualInt16.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000FD8 RID: 4056 RVA: 0x0005B104 File Offset: 0x00059304
			// Note: this type is marked as 'beforefieldinit'.
			static GreaterThanOrEqualInt16()
			{
				Il2CppClassPointerStore<GreaterThanOrEqualInstruction.GreaterThanOrEqualInt16>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GreaterThanOrEqualInstruction>.NativeClassPtr, "GreaterThanOrEqualInt16");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GreaterThanOrEqualInstruction.GreaterThanOrEqualInt16>.NativeClassPtr);
				GreaterThanOrEqualInstruction.GreaterThanOrEqualInt16.NativeMethodInfoPtr__ctor_Public_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GreaterThanOrEqualInstruction.GreaterThanOrEqualInt16>.NativeClassPtr, 100665307);
				GreaterThanOrEqualInstruction.GreaterThanOrEqualInt16.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GreaterThanOrEqualInstruction.GreaterThanOrEqualInt16>.NativeClassPtr, 100665308);
			}

			// Token: 0x06000FD9 RID: 4057 RVA: 0x0005B02F File Offset: 0x0005922F
			public GreaterThanOrEqualInt16(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000B12 RID: 2834
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_0;

			// Token: 0x04000B13 RID: 2835
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;
		}

		// Token: 0x020001BA RID: 442
		public sealed class GreaterThanOrEqualChar : GreaterThanOrEqualInstruction
		{
			// Token: 0x06000FDA RID: 4058 RVA: 0x0005B158 File Offset: 0x00059358
			[CallerCount(194)]
			[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe GreaterThanOrEqualChar(Object nullValue)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GreaterThanOrEqualInstruction.GreaterThanOrEqualChar>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(nullValue);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GreaterThanOrEqualInstruction.GreaterThanOrEqualChar.NativeMethodInfoPtr__ctor_Public_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000FDB RID: 4059 RVA: 0x0005B1BC File Offset: 0x000593BC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 862317, XrefRangeEnd = 862326, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GreaterThanOrEqualInstruction.GreaterThanOrEqualChar.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000FDC RID: 4060 RVA: 0x0005B224 File Offset: 0x00059424
			// Note: this type is marked as 'beforefieldinit'.
			static GreaterThanOrEqualChar()
			{
				Il2CppClassPointerStore<GreaterThanOrEqualInstruction.GreaterThanOrEqualChar>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GreaterThanOrEqualInstruction>.NativeClassPtr, "GreaterThanOrEqualChar");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GreaterThanOrEqualInstruction.GreaterThanOrEqualChar>.NativeClassPtr);
				GreaterThanOrEqualInstruction.GreaterThanOrEqualChar.NativeMethodInfoPtr__ctor_Public_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GreaterThanOrEqualInstruction.GreaterThanOrEqualChar>.NativeClassPtr, 100665309);
				GreaterThanOrEqualInstruction.GreaterThanOrEqualChar.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GreaterThanOrEqualInstruction.GreaterThanOrEqualChar>.NativeClassPtr, 100665310);
			}

			// Token: 0x06000FDD RID: 4061 RVA: 0x0005B02F File Offset: 0x0005922F
			public GreaterThanOrEqualChar(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000B14 RID: 2836
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_0;

			// Token: 0x04000B15 RID: 2837
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;
		}

		// Token: 0x020001BB RID: 443
		public sealed class GreaterThanOrEqualInt32 : GreaterThanOrEqualInstruction
		{
			// Token: 0x06000FDE RID: 4062 RVA: 0x0005B278 File Offset: 0x00059478
			[CallerCount(194)]
			[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe GreaterThanOrEqualInt32(Object nullValue)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GreaterThanOrEqualInstruction.GreaterThanOrEqualInt32>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(nullValue);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GreaterThanOrEqualInstruction.GreaterThanOrEqualInt32.NativeMethodInfoPtr__ctor_Public_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000FDF RID: 4063 RVA: 0x0005B2DC File Offset: 0x000594DC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 862326, XrefRangeEnd = 862335, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GreaterThanOrEqualInstruction.GreaterThanOrEqualInt32.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000FE0 RID: 4064 RVA: 0x0005B344 File Offset: 0x00059544
			// Note: this type is marked as 'beforefieldinit'.
			static GreaterThanOrEqualInt32()
			{
				Il2CppClassPointerStore<GreaterThanOrEqualInstruction.GreaterThanOrEqualInt32>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GreaterThanOrEqualInstruction>.NativeClassPtr, "GreaterThanOrEqualInt32");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GreaterThanOrEqualInstruction.GreaterThanOrEqualInt32>.NativeClassPtr);
				GreaterThanOrEqualInstruction.GreaterThanOrEqualInt32.NativeMethodInfoPtr__ctor_Public_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GreaterThanOrEqualInstruction.GreaterThanOrEqualInt32>.NativeClassPtr, 100665311);
				GreaterThanOrEqualInstruction.GreaterThanOrEqualInt32.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GreaterThanOrEqualInstruction.GreaterThanOrEqualInt32>.NativeClassPtr, 100665312);
			}

			// Token: 0x06000FE1 RID: 4065 RVA: 0x0005B02F File Offset: 0x0005922F
			public GreaterThanOrEqualInt32(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000B16 RID: 2838
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_0;

			// Token: 0x04000B17 RID: 2839
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;
		}

		// Token: 0x020001BC RID: 444
		public sealed class GreaterThanOrEqualInt64 : GreaterThanOrEqualInstruction
		{
			// Token: 0x06000FE2 RID: 4066 RVA: 0x0005B398 File Offset: 0x00059598
			[CallerCount(194)]
			[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe GreaterThanOrEqualInt64(Object nullValue)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GreaterThanOrEqualInstruction.GreaterThanOrEqualInt64>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(nullValue);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GreaterThanOrEqualInstruction.GreaterThanOrEqualInt64.NativeMethodInfoPtr__ctor_Public_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000FE3 RID: 4067 RVA: 0x0005B3FC File Offset: 0x000595FC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 862335, XrefRangeEnd = 862344, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GreaterThanOrEqualInstruction.GreaterThanOrEqualInt64.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000FE4 RID: 4068 RVA: 0x0005B464 File Offset: 0x00059664
			// Note: this type is marked as 'beforefieldinit'.
			static GreaterThanOrEqualInt64()
			{
				Il2CppClassPointerStore<GreaterThanOrEqualInstruction.GreaterThanOrEqualInt64>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GreaterThanOrEqualInstruction>.NativeClassPtr, "GreaterThanOrEqualInt64");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GreaterThanOrEqualInstruction.GreaterThanOrEqualInt64>.NativeClassPtr);
				GreaterThanOrEqualInstruction.GreaterThanOrEqualInt64.NativeMethodInfoPtr__ctor_Public_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GreaterThanOrEqualInstruction.GreaterThanOrEqualInt64>.NativeClassPtr, 100665313);
				GreaterThanOrEqualInstruction.GreaterThanOrEqualInt64.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GreaterThanOrEqualInstruction.GreaterThanOrEqualInt64>.NativeClassPtr, 100665314);
			}

			// Token: 0x06000FE5 RID: 4069 RVA: 0x0005B02F File Offset: 0x0005922F
			public GreaterThanOrEqualInt64(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000B18 RID: 2840
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_0;

			// Token: 0x04000B19 RID: 2841
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;
		}

		// Token: 0x020001BD RID: 445
		public sealed class GreaterThanOrEqualByte : GreaterThanOrEqualInstruction
		{
			// Token: 0x06000FE6 RID: 4070 RVA: 0x0005B4B8 File Offset: 0x000596B8
			[CallerCount(194)]
			[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe GreaterThanOrEqualByte(Object nullValue)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GreaterThanOrEqualInstruction.GreaterThanOrEqualByte>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(nullValue);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GreaterThanOrEqualInstruction.GreaterThanOrEqualByte.NativeMethodInfoPtr__ctor_Public_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000FE7 RID: 4071 RVA: 0x0005B51C File Offset: 0x0005971C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 862344, XrefRangeEnd = 862353, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GreaterThanOrEqualInstruction.GreaterThanOrEqualByte.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000FE8 RID: 4072 RVA: 0x0005B584 File Offset: 0x00059784
			// Note: this type is marked as 'beforefieldinit'.
			static GreaterThanOrEqualByte()
			{
				Il2CppClassPointerStore<GreaterThanOrEqualInstruction.GreaterThanOrEqualByte>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GreaterThanOrEqualInstruction>.NativeClassPtr, "GreaterThanOrEqualByte");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GreaterThanOrEqualInstruction.GreaterThanOrEqualByte>.NativeClassPtr);
				GreaterThanOrEqualInstruction.GreaterThanOrEqualByte.NativeMethodInfoPtr__ctor_Public_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GreaterThanOrEqualInstruction.GreaterThanOrEqualByte>.NativeClassPtr, 100665315);
				GreaterThanOrEqualInstruction.GreaterThanOrEqualByte.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GreaterThanOrEqualInstruction.GreaterThanOrEqualByte>.NativeClassPtr, 100665316);
			}

			// Token: 0x06000FE9 RID: 4073 RVA: 0x0005B02F File Offset: 0x0005922F
			public GreaterThanOrEqualByte(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000B1A RID: 2842
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_0;

			// Token: 0x04000B1B RID: 2843
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;
		}

		// Token: 0x020001BE RID: 446
		public sealed class GreaterThanOrEqualUInt16 : GreaterThanOrEqualInstruction
		{
			// Token: 0x06000FEA RID: 4074 RVA: 0x0005B5D8 File Offset: 0x000597D8
			[CallerCount(194)]
			[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe GreaterThanOrEqualUInt16(Object nullValue)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GreaterThanOrEqualInstruction.GreaterThanOrEqualUInt16>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(nullValue);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GreaterThanOrEqualInstruction.GreaterThanOrEqualUInt16.NativeMethodInfoPtr__ctor_Public_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000FEB RID: 4075 RVA: 0x0005B63C File Offset: 0x0005983C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 862353, XrefRangeEnd = 862362, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GreaterThanOrEqualInstruction.GreaterThanOrEqualUInt16.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000FEC RID: 4076 RVA: 0x0005B6A4 File Offset: 0x000598A4
			// Note: this type is marked as 'beforefieldinit'.
			static GreaterThanOrEqualUInt16()
			{
				Il2CppClassPointerStore<GreaterThanOrEqualInstruction.GreaterThanOrEqualUInt16>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GreaterThanOrEqualInstruction>.NativeClassPtr, "GreaterThanOrEqualUInt16");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GreaterThanOrEqualInstruction.GreaterThanOrEqualUInt16>.NativeClassPtr);
				GreaterThanOrEqualInstruction.GreaterThanOrEqualUInt16.NativeMethodInfoPtr__ctor_Public_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GreaterThanOrEqualInstruction.GreaterThanOrEqualUInt16>.NativeClassPtr, 100665317);
				GreaterThanOrEqualInstruction.GreaterThanOrEqualUInt16.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GreaterThanOrEqualInstruction.GreaterThanOrEqualUInt16>.NativeClassPtr, 100665318);
			}

			// Token: 0x06000FED RID: 4077 RVA: 0x0005B02F File Offset: 0x0005922F
			public GreaterThanOrEqualUInt16(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000B1C RID: 2844
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_0;

			// Token: 0x04000B1D RID: 2845
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;
		}

		// Token: 0x020001BF RID: 447
		public sealed class GreaterThanOrEqualUInt32 : GreaterThanOrEqualInstruction
		{
			// Token: 0x06000FEE RID: 4078 RVA: 0x0005B6F8 File Offset: 0x000598F8
			[CallerCount(194)]
			[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe GreaterThanOrEqualUInt32(Object nullValue)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GreaterThanOrEqualInstruction.GreaterThanOrEqualUInt32>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(nullValue);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GreaterThanOrEqualInstruction.GreaterThanOrEqualUInt32.NativeMethodInfoPtr__ctor_Public_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000FEF RID: 4079 RVA: 0x0005B75C File Offset: 0x0005995C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 862362, XrefRangeEnd = 862371, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GreaterThanOrEqualInstruction.GreaterThanOrEqualUInt32.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000FF0 RID: 4080 RVA: 0x0005B7C4 File Offset: 0x000599C4
			// Note: this type is marked as 'beforefieldinit'.
			static GreaterThanOrEqualUInt32()
			{
				Il2CppClassPointerStore<GreaterThanOrEqualInstruction.GreaterThanOrEqualUInt32>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GreaterThanOrEqualInstruction>.NativeClassPtr, "GreaterThanOrEqualUInt32");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GreaterThanOrEqualInstruction.GreaterThanOrEqualUInt32>.NativeClassPtr);
				GreaterThanOrEqualInstruction.GreaterThanOrEqualUInt32.NativeMethodInfoPtr__ctor_Public_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GreaterThanOrEqualInstruction.GreaterThanOrEqualUInt32>.NativeClassPtr, 100665319);
				GreaterThanOrEqualInstruction.GreaterThanOrEqualUInt32.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GreaterThanOrEqualInstruction.GreaterThanOrEqualUInt32>.NativeClassPtr, 100665320);
			}

			// Token: 0x06000FF1 RID: 4081 RVA: 0x0005B02F File Offset: 0x0005922F
			public GreaterThanOrEqualUInt32(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000B1E RID: 2846
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_0;

			// Token: 0x04000B1F RID: 2847
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;
		}

		// Token: 0x020001C0 RID: 448
		public sealed class GreaterThanOrEqualUInt64 : GreaterThanOrEqualInstruction
		{
			// Token: 0x06000FF2 RID: 4082 RVA: 0x0005B818 File Offset: 0x00059A18
			[CallerCount(194)]
			[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe GreaterThanOrEqualUInt64(Object nullValue)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GreaterThanOrEqualInstruction.GreaterThanOrEqualUInt64>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(nullValue);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GreaterThanOrEqualInstruction.GreaterThanOrEqualUInt64.NativeMethodInfoPtr__ctor_Public_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000FF3 RID: 4083 RVA: 0x0005B87C File Offset: 0x00059A7C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 862371, XrefRangeEnd = 862380, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GreaterThanOrEqualInstruction.GreaterThanOrEqualUInt64.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000FF4 RID: 4084 RVA: 0x0005B8E4 File Offset: 0x00059AE4
			// Note: this type is marked as 'beforefieldinit'.
			static GreaterThanOrEqualUInt64()
			{
				Il2CppClassPointerStore<GreaterThanOrEqualInstruction.GreaterThanOrEqualUInt64>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GreaterThanOrEqualInstruction>.NativeClassPtr, "GreaterThanOrEqualUInt64");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GreaterThanOrEqualInstruction.GreaterThanOrEqualUInt64>.NativeClassPtr);
				GreaterThanOrEqualInstruction.GreaterThanOrEqualUInt64.NativeMethodInfoPtr__ctor_Public_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GreaterThanOrEqualInstruction.GreaterThanOrEqualUInt64>.NativeClassPtr, 100665321);
				GreaterThanOrEqualInstruction.GreaterThanOrEqualUInt64.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GreaterThanOrEqualInstruction.GreaterThanOrEqualUInt64>.NativeClassPtr, 100665322);
			}

			// Token: 0x06000FF5 RID: 4085 RVA: 0x0005B02F File Offset: 0x0005922F
			public GreaterThanOrEqualUInt64(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000B20 RID: 2848
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_0;

			// Token: 0x04000B21 RID: 2849
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;
		}

		// Token: 0x020001C1 RID: 449
		public sealed class GreaterThanOrEqualSingle : GreaterThanOrEqualInstruction
		{
			// Token: 0x06000FF6 RID: 4086 RVA: 0x0005B938 File Offset: 0x00059B38
			[CallerCount(194)]
			[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe GreaterThanOrEqualSingle(Object nullValue)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GreaterThanOrEqualInstruction.GreaterThanOrEqualSingle>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(nullValue);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GreaterThanOrEqualInstruction.GreaterThanOrEqualSingle.NativeMethodInfoPtr__ctor_Public_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000FF7 RID: 4087 RVA: 0x0005B99C File Offset: 0x00059B9C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 862380, XrefRangeEnd = 862389, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GreaterThanOrEqualInstruction.GreaterThanOrEqualSingle.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000FF8 RID: 4088 RVA: 0x0005BA04 File Offset: 0x00059C04
			// Note: this type is marked as 'beforefieldinit'.
			static GreaterThanOrEqualSingle()
			{
				Il2CppClassPointerStore<GreaterThanOrEqualInstruction.GreaterThanOrEqualSingle>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GreaterThanOrEqualInstruction>.NativeClassPtr, "GreaterThanOrEqualSingle");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GreaterThanOrEqualInstruction.GreaterThanOrEqualSingle>.NativeClassPtr);
				GreaterThanOrEqualInstruction.GreaterThanOrEqualSingle.NativeMethodInfoPtr__ctor_Public_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GreaterThanOrEqualInstruction.GreaterThanOrEqualSingle>.NativeClassPtr, 100665323);
				GreaterThanOrEqualInstruction.GreaterThanOrEqualSingle.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GreaterThanOrEqualInstruction.GreaterThanOrEqualSingle>.NativeClassPtr, 100665324);
			}

			// Token: 0x06000FF9 RID: 4089 RVA: 0x0005B02F File Offset: 0x0005922F
			public GreaterThanOrEqualSingle(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000B22 RID: 2850
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_0;

			// Token: 0x04000B23 RID: 2851
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;
		}

		// Token: 0x020001C2 RID: 450
		public sealed class GreaterThanOrEqualDouble : GreaterThanOrEqualInstruction
		{
			// Token: 0x06000FFA RID: 4090 RVA: 0x0005BA58 File Offset: 0x00059C58
			[CallerCount(194)]
			[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe GreaterThanOrEqualDouble(Object nullValue)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GreaterThanOrEqualInstruction.GreaterThanOrEqualDouble>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(nullValue);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GreaterThanOrEqualInstruction.GreaterThanOrEqualDouble.NativeMethodInfoPtr__ctor_Public_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000FFB RID: 4091 RVA: 0x0005BABC File Offset: 0x00059CBC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 862389, XrefRangeEnd = 862398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GreaterThanOrEqualInstruction.GreaterThanOrEqualDouble.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000FFC RID: 4092 RVA: 0x0005BB24 File Offset: 0x00059D24
			// Note: this type is marked as 'beforefieldinit'.
			static GreaterThanOrEqualDouble()
			{
				Il2CppClassPointerStore<GreaterThanOrEqualInstruction.GreaterThanOrEqualDouble>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GreaterThanOrEqualInstruction>.NativeClassPtr, "GreaterThanOrEqualDouble");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GreaterThanOrEqualInstruction.GreaterThanOrEqualDouble>.NativeClassPtr);
				GreaterThanOrEqualInstruction.GreaterThanOrEqualDouble.NativeMethodInfoPtr__ctor_Public_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GreaterThanOrEqualInstruction.GreaterThanOrEqualDouble>.NativeClassPtr, 100665325);
				GreaterThanOrEqualInstruction.GreaterThanOrEqualDouble.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GreaterThanOrEqualInstruction.GreaterThanOrEqualDouble>.NativeClassPtr, 100665326);
			}

			// Token: 0x06000FFD RID: 4093 RVA: 0x0005B02F File Offset: 0x0005922F
			public GreaterThanOrEqualDouble(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000B24 RID: 2852
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_0;

			// Token: 0x04000B25 RID: 2853
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;
		}
	}
}
