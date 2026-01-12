using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x020002E5 RID: 741
	public class NullableMethodCallInstruction : Instruction
	{
		// Token: 0x1700062A RID: 1578
		// (get) Token: 0x06001845 RID: 6213 RVA: 0x00088A54 File Offset: 0x00086C54
		public unsafe override int ConsumedStack
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 504654, RefRangeEnd = 504670, XrefRangeStart = 504654, XrefRangeEnd = 504670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NullableMethodCallInstruction.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700062B RID: 1579
		// (get) Token: 0x06001846 RID: 6214 RVA: 0x00088AB0 File Offset: 0x00086CB0
		public unsafe override int ProducedStack
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 504654, RefRangeEnd = 504670, XrefRangeStart = 504654, XrefRangeEnd = 504670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NullableMethodCallInstruction.NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700062C RID: 1580
		// (get) Token: 0x06001847 RID: 6215 RVA: 0x00088B0C File Offset: 0x00086D0C
		public unsafe override string InstructionName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 870758, XrefRangeEnd = 870760, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NullableMethodCallInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001848 RID: 6216 RVA: 0x00088B64 File Offset: 0x00086D64
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NullableMethodCallInstruction()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NullableMethodCallInstruction>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullableMethodCallInstruction.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001849 RID: 6217 RVA: 0x00088BB0 File Offset: 0x00086DB0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 870783, RefRangeEnd = 870786, XrefRangeStart = 870760, XrefRangeEnd = 870783, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Instruction Create(string method, int argCount, MethodInfo mi)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(method);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref argCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mi);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullableMethodCallInstruction.NativeMethodInfoPtr_Create_Public_Static_Instruction_String_Int32_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr3) : null;
		}

		// Token: 0x0600184A RID: 6218 RVA: 0x00088C3C File Offset: 0x00086E3C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 870795, RefRangeEnd = 870796, XrefRangeStart = 870786, XrefRangeEnd = 870795, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Instruction CreateGetValue()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullableMethodCallInstruction.NativeMethodInfoPtr_CreateGetValue_Public_Static_Instruction_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr3) : null;
		}

		// Token: 0x0600184B RID: 6219 RVA: 0x00088C84 File Offset: 0x00086E84
		// Note: this type is marked as 'beforefieldinit'.
		static NullableMethodCallInstruction()
		{
			Il2CppClassPointerStore<NullableMethodCallInstruction>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "NullableMethodCallInstruction");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NullableMethodCallInstruction>.NativeClassPtr);
			NullableMethodCallInstruction.NativeFieldInfoPtr_s_hasValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NullableMethodCallInstruction>.NativeClassPtr, "s_hasValue");
			NullableMethodCallInstruction.NativeFieldInfoPtr_s_value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NullableMethodCallInstruction>.NativeClassPtr, "s_value");
			NullableMethodCallInstruction.NativeFieldInfoPtr_s_equals = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NullableMethodCallInstruction>.NativeClassPtr, "s_equals");
			NullableMethodCallInstruction.NativeFieldInfoPtr_s_getHashCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NullableMethodCallInstruction>.NativeClassPtr, "s_getHashCode");
			NullableMethodCallInstruction.NativeFieldInfoPtr_s_getValueOrDefault1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NullableMethodCallInstruction>.NativeClassPtr, "s_getValueOrDefault1");
			NullableMethodCallInstruction.NativeFieldInfoPtr_s_toString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NullableMethodCallInstruction>.NativeClassPtr, "s_toString");
			NullableMethodCallInstruction.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullableMethodCallInstruction>.NativeClassPtr, 100666285);
			NullableMethodCallInstruction.NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullableMethodCallInstruction>.NativeClassPtr, 100666286);
			NullableMethodCallInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullableMethodCallInstruction>.NativeClassPtr, 100666287);
			NullableMethodCallInstruction.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullableMethodCallInstruction>.NativeClassPtr, 100666288);
			NullableMethodCallInstruction.NativeMethodInfoPtr_Create_Public_Static_Instruction_String_Int32_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullableMethodCallInstruction>.NativeClassPtr, 100666289);
			NullableMethodCallInstruction.NativeMethodInfoPtr_CreateGetValue_Public_Static_Instruction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullableMethodCallInstruction>.NativeClassPtr, 100666290);
		}

		// Token: 0x0600184C RID: 6220 RVA: 0x0004AD90 File Offset: 0x00048F90
		public NullableMethodCallInstruction(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000624 RID: 1572
		// (get) Token: 0x0600184D RID: 6221 RVA: 0x00088DA4 File Offset: 0x00086FA4
		// (set) Token: 0x0600184E RID: 6222 RVA: 0x00088DCF File Offset: 0x00086FCF
		public unsafe static NullableMethodCallInstruction s_hasValue
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NullableMethodCallInstruction.NativeFieldInfoPtr_s_hasValue, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NullableMethodCallInstruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NullableMethodCallInstruction.NativeFieldInfoPtr_s_hasValue, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000625 RID: 1573
		// (get) Token: 0x0600184F RID: 6223 RVA: 0x00088DE4 File Offset: 0x00086FE4
		// (set) Token: 0x06001850 RID: 6224 RVA: 0x00088E0F File Offset: 0x0008700F
		public unsafe static NullableMethodCallInstruction s_value
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NullableMethodCallInstruction.NativeFieldInfoPtr_s_value, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NullableMethodCallInstruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NullableMethodCallInstruction.NativeFieldInfoPtr_s_value, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000626 RID: 1574
		// (get) Token: 0x06001851 RID: 6225 RVA: 0x00088E24 File Offset: 0x00087024
		// (set) Token: 0x06001852 RID: 6226 RVA: 0x00088E4F File Offset: 0x0008704F
		public unsafe static NullableMethodCallInstruction s_equals
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NullableMethodCallInstruction.NativeFieldInfoPtr_s_equals, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NullableMethodCallInstruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NullableMethodCallInstruction.NativeFieldInfoPtr_s_equals, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000627 RID: 1575
		// (get) Token: 0x06001853 RID: 6227 RVA: 0x00088E64 File Offset: 0x00087064
		// (set) Token: 0x06001854 RID: 6228 RVA: 0x00088E8F File Offset: 0x0008708F
		public unsafe static NullableMethodCallInstruction s_getHashCode
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NullableMethodCallInstruction.NativeFieldInfoPtr_s_getHashCode, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NullableMethodCallInstruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NullableMethodCallInstruction.NativeFieldInfoPtr_s_getHashCode, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000628 RID: 1576
		// (get) Token: 0x06001855 RID: 6229 RVA: 0x00088EA4 File Offset: 0x000870A4
		// (set) Token: 0x06001856 RID: 6230 RVA: 0x00088ECF File Offset: 0x000870CF
		public unsafe static NullableMethodCallInstruction s_getValueOrDefault1
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NullableMethodCallInstruction.NativeFieldInfoPtr_s_getValueOrDefault1, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NullableMethodCallInstruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NullableMethodCallInstruction.NativeFieldInfoPtr_s_getValueOrDefault1, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000629 RID: 1577
		// (get) Token: 0x06001857 RID: 6231 RVA: 0x00088EE4 File Offset: 0x000870E4
		// (set) Token: 0x06001858 RID: 6232 RVA: 0x00088F0F File Offset: 0x0008710F
		public unsafe static NullableMethodCallInstruction s_toString
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NullableMethodCallInstruction.NativeFieldInfoPtr_s_toString, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NullableMethodCallInstruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NullableMethodCallInstruction.NativeFieldInfoPtr_s_toString, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400106D RID: 4205
		private static readonly IntPtr NativeFieldInfoPtr_s_hasValue;

		// Token: 0x0400106E RID: 4206
		private static readonly IntPtr NativeFieldInfoPtr_s_value;

		// Token: 0x0400106F RID: 4207
		private static readonly IntPtr NativeFieldInfoPtr_s_equals;

		// Token: 0x04001070 RID: 4208
		private static readonly IntPtr NativeFieldInfoPtr_s_getHashCode;

		// Token: 0x04001071 RID: 4209
		private static readonly IntPtr NativeFieldInfoPtr_s_getValueOrDefault1;

		// Token: 0x04001072 RID: 4210
		private static readonly IntPtr NativeFieldInfoPtr_s_toString;

		// Token: 0x04001073 RID: 4211
		private static readonly IntPtr NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0;

		// Token: 0x04001074 RID: 4212
		private static readonly IntPtr NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0;

		// Token: 0x04001075 RID: 4213
		private static readonly IntPtr NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0;

		// Token: 0x04001076 RID: 4214
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x04001077 RID: 4215
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_Instruction_String_Int32_MethodInfo_0;

		// Token: 0x04001078 RID: 4216
		private static readonly IntPtr NativeMethodInfoPtr_CreateGetValue_Public_Static_Instruction_0;

		// Token: 0x020002E6 RID: 742
		public sealed class HasValue : NullableMethodCallInstruction
		{
			// Token: 0x06001859 RID: 6233 RVA: 0x00088F24 File Offset: 0x00087124
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 870729, XrefRangeEnd = 870731, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullableMethodCallInstruction.HasValue.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600185A RID: 6234 RVA: 0x00088F8C File Offset: 0x0008718C
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe HasValue()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NullableMethodCallInstruction.HasValue>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullableMethodCallInstruction.HasValue.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600185B RID: 6235 RVA: 0x00088FD8 File Offset: 0x000871D8
			// Note: this type is marked as 'beforefieldinit'.
			static HasValue()
			{
				Il2CppClassPointerStore<NullableMethodCallInstruction.HasValue>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NullableMethodCallInstruction>.NativeClassPtr, "HasValue");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NullableMethodCallInstruction.HasValue>.NativeClassPtr);
				NullableMethodCallInstruction.HasValue.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullableMethodCallInstruction.HasValue>.NativeClassPtr, 100666291);
				NullableMethodCallInstruction.HasValue.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullableMethodCallInstruction.HasValue>.NativeClassPtr, 100666292);
			}

			// Token: 0x0600185C RID: 6236 RVA: 0x0008902B File Offset: 0x0008722B
			public HasValue(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04001079 RID: 4217
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x0400107A RID: 4218
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020002E7 RID: 743
		public sealed class GetValue : NullableMethodCallInstruction
		{
			// Token: 0x0600185D RID: 6237 RVA: 0x00089034 File Offset: 0x00087234
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 870731, XrefRangeEnd = 870733, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullableMethodCallInstruction.GetValue.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600185E RID: 6238 RVA: 0x0008909C File Offset: 0x0008729C
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe GetValue()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NullableMethodCallInstruction.GetValue>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullableMethodCallInstruction.GetValue.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600185F RID: 6239 RVA: 0x000890E8 File Offset: 0x000872E8
			// Note: this type is marked as 'beforefieldinit'.
			static GetValue()
			{
				Il2CppClassPointerStore<NullableMethodCallInstruction.GetValue>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NullableMethodCallInstruction>.NativeClassPtr, "GetValue");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NullableMethodCallInstruction.GetValue>.NativeClassPtr);
				NullableMethodCallInstruction.GetValue.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullableMethodCallInstruction.GetValue>.NativeClassPtr, 100666293);
				NullableMethodCallInstruction.GetValue.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullableMethodCallInstruction.GetValue>.NativeClassPtr, 100666294);
			}

			// Token: 0x06001860 RID: 6240 RVA: 0x0008902B File Offset: 0x0008722B
			public GetValue(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0400107B RID: 4219
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x0400107C RID: 4220
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020002E8 RID: 744
		public sealed class GetValueOrDefault : NullableMethodCallInstruction
		{
			// Token: 0x06001861 RID: 6241 RVA: 0x0008913C File Offset: 0x0008733C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 870733, XrefRangeEnd = 870736, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe GetValueOrDefault(MethodInfo mi)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NullableMethodCallInstruction.GetValueOrDefault>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(mi);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullableMethodCallInstruction.GetValueOrDefault.NativeMethodInfoPtr__ctor_Public_Void_MethodInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001862 RID: 6242 RVA: 0x000891A0 File Offset: 0x000873A0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 870736, XrefRangeEnd = 870740, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullableMethodCallInstruction.GetValueOrDefault.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001863 RID: 6243 RVA: 0x00089208 File Offset: 0x00087408
			// Note: this type is marked as 'beforefieldinit'.
			static GetValueOrDefault()
			{
				Il2CppClassPointerStore<NullableMethodCallInstruction.GetValueOrDefault>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NullableMethodCallInstruction>.NativeClassPtr, "GetValueOrDefault");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NullableMethodCallInstruction.GetValueOrDefault>.NativeClassPtr);
				NullableMethodCallInstruction.GetValueOrDefault.NativeFieldInfoPtr__defaultValueType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NullableMethodCallInstruction.GetValueOrDefault>.NativeClassPtr, "_defaultValueType");
				NullableMethodCallInstruction.GetValueOrDefault.NativeMethodInfoPtr__ctor_Public_Void_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullableMethodCallInstruction.GetValueOrDefault>.NativeClassPtr, 100666295);
				NullableMethodCallInstruction.GetValueOrDefault.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullableMethodCallInstruction.GetValueOrDefault>.NativeClassPtr, 100666296);
			}

			// Token: 0x06001864 RID: 6244 RVA: 0x0008902B File Offset: 0x0008722B
			public GetValueOrDefault(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700062D RID: 1581
			// (get) Token: 0x06001865 RID: 6245 RVA: 0x00089270 File Offset: 0x00087470
			// (set) Token: 0x06001866 RID: 6246 RVA: 0x000892A4 File Offset: 0x000874A4
			public unsafe Type _defaultValueType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NullableMethodCallInstruction.GetValueOrDefault.NativeFieldInfoPtr__defaultValueType);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NullableMethodCallInstruction.GetValueOrDefault.NativeFieldInfoPtr__defaultValueType), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400107D RID: 4221
			private static readonly IntPtr NativeFieldInfoPtr__defaultValueType;

			// Token: 0x0400107E RID: 4222
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MethodInfo_0;

			// Token: 0x0400107F RID: 4223
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;
		}

		// Token: 0x020002E9 RID: 745
		public sealed class GetValueOrDefault1 : NullableMethodCallInstruction
		{
			// Token: 0x1700062E RID: 1582
			// (get) Token: 0x06001867 RID: 6247 RVA: 0x000892CC File Offset: 0x000874CC
			public unsafe override int ConsumedStack
			{
				[CallerCount(4)]
				[CachedScanResults(RefRangeStart = 503578, RefRangeEnd = 503582, XrefRangeStart = 503578, XrefRangeEnd = 503582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullableMethodCallInstruction.GetValueOrDefault1.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001868 RID: 6248 RVA: 0x0008931C File Offset: 0x0008751C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 870740, XrefRangeEnd = 870743, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullableMethodCallInstruction.GetValueOrDefault1.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001869 RID: 6249 RVA: 0x00089384 File Offset: 0x00087584
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe GetValueOrDefault1()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NullableMethodCallInstruction.GetValueOrDefault1>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullableMethodCallInstruction.GetValueOrDefault1.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600186A RID: 6250 RVA: 0x000893D0 File Offset: 0x000875D0
			// Note: this type is marked as 'beforefieldinit'.
			static GetValueOrDefault1()
			{
				Il2CppClassPointerStore<NullableMethodCallInstruction.GetValueOrDefault1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NullableMethodCallInstruction>.NativeClassPtr, "GetValueOrDefault1");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NullableMethodCallInstruction.GetValueOrDefault1>.NativeClassPtr);
				NullableMethodCallInstruction.GetValueOrDefault1.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullableMethodCallInstruction.GetValueOrDefault1>.NativeClassPtr, 100666297);
				NullableMethodCallInstruction.GetValueOrDefault1.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullableMethodCallInstruction.GetValueOrDefault1>.NativeClassPtr, 100666298);
				NullableMethodCallInstruction.GetValueOrDefault1.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullableMethodCallInstruction.GetValueOrDefault1>.NativeClassPtr, 100666299);
			}

			// Token: 0x0600186B RID: 6251 RVA: 0x0008902B File Offset: 0x0008722B
			public GetValueOrDefault1(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04001080 RID: 4224
			private static readonly IntPtr NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0;

			// Token: 0x04001081 RID: 4225
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04001082 RID: 4226
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020002EA RID: 746
		public sealed class EqualsClass : NullableMethodCallInstruction
		{
			// Token: 0x1700062F RID: 1583
			// (get) Token: 0x0600186C RID: 6252 RVA: 0x00089438 File Offset: 0x00087638
			public unsafe override int ConsumedStack
			{
				[CallerCount(4)]
				[CachedScanResults(RefRangeStart = 503578, RefRangeEnd = 503582, XrefRangeStart = 503578, XrefRangeEnd = 503582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullableMethodCallInstruction.EqualsClass.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600186D RID: 6253 RVA: 0x00089488 File Offset: 0x00087688
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 870743, XrefRangeEnd = 870751, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullableMethodCallInstruction.EqualsClass.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600186E RID: 6254 RVA: 0x000894F0 File Offset: 0x000876F0
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe EqualsClass()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NullableMethodCallInstruction.EqualsClass>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullableMethodCallInstruction.EqualsClass.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600186F RID: 6255 RVA: 0x0008953C File Offset: 0x0008773C
			// Note: this type is marked as 'beforefieldinit'.
			static EqualsClass()
			{
				Il2CppClassPointerStore<NullableMethodCallInstruction.EqualsClass>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NullableMethodCallInstruction>.NativeClassPtr, "EqualsClass");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NullableMethodCallInstruction.EqualsClass>.NativeClassPtr);
				NullableMethodCallInstruction.EqualsClass.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullableMethodCallInstruction.EqualsClass>.NativeClassPtr, 100666300);
				NullableMethodCallInstruction.EqualsClass.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullableMethodCallInstruction.EqualsClass>.NativeClassPtr, 100666301);
				NullableMethodCallInstruction.EqualsClass.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullableMethodCallInstruction.EqualsClass>.NativeClassPtr, 100666302);
			}

			// Token: 0x06001870 RID: 6256 RVA: 0x0008902B File Offset: 0x0008722B
			public EqualsClass(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04001083 RID: 4227
			private static readonly IntPtr NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0;

			// Token: 0x04001084 RID: 4228
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04001085 RID: 4229
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020002EB RID: 747
		public sealed class ToStringClass : NullableMethodCallInstruction
		{
			// Token: 0x06001871 RID: 6257 RVA: 0x000895A4 File Offset: 0x000877A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 870751, XrefRangeEnd = 870756, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullableMethodCallInstruction.ToStringClass.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001872 RID: 6258 RVA: 0x0008960C File Offset: 0x0008780C
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ToStringClass()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NullableMethodCallInstruction.ToStringClass>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullableMethodCallInstruction.ToStringClass.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001873 RID: 6259 RVA: 0x00089658 File Offset: 0x00087858
			// Note: this type is marked as 'beforefieldinit'.
			static ToStringClass()
			{
				Il2CppClassPointerStore<NullableMethodCallInstruction.ToStringClass>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NullableMethodCallInstruction>.NativeClassPtr, "ToStringClass");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NullableMethodCallInstruction.ToStringClass>.NativeClassPtr);
				NullableMethodCallInstruction.ToStringClass.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullableMethodCallInstruction.ToStringClass>.NativeClassPtr, 100666303);
				NullableMethodCallInstruction.ToStringClass.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullableMethodCallInstruction.ToStringClass>.NativeClassPtr, 100666304);
			}

			// Token: 0x06001874 RID: 6260 RVA: 0x0008902B File Offset: 0x0008722B
			public ToStringClass(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04001086 RID: 4230
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04001087 RID: 4231
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020002EC RID: 748
		public sealed class GetHashCodeClass : NullableMethodCallInstruction
		{
			// Token: 0x06001875 RID: 6261 RVA: 0x000896AC File Offset: 0x000878AC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 870756, XrefRangeEnd = 870758, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullableMethodCallInstruction.GetHashCodeClass.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001876 RID: 6262 RVA: 0x00089714 File Offset: 0x00087914
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe GetHashCodeClass()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NullableMethodCallInstruction.GetHashCodeClass>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullableMethodCallInstruction.GetHashCodeClass.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001877 RID: 6263 RVA: 0x00089760 File Offset: 0x00087960
			// Note: this type is marked as 'beforefieldinit'.
			static GetHashCodeClass()
			{
				Il2CppClassPointerStore<NullableMethodCallInstruction.GetHashCodeClass>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NullableMethodCallInstruction>.NativeClassPtr, "GetHashCodeClass");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NullableMethodCallInstruction.GetHashCodeClass>.NativeClassPtr);
				NullableMethodCallInstruction.GetHashCodeClass.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullableMethodCallInstruction.GetHashCodeClass>.NativeClassPtr, 100666305);
				NullableMethodCallInstruction.GetHashCodeClass.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullableMethodCallInstruction.GetHashCodeClass>.NativeClassPtr, 100666306);
			}

			// Token: 0x06001878 RID: 6264 RVA: 0x0008902B File Offset: 0x0008722B
			public GetHashCodeClass(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04001088 RID: 4232
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04001089 RID: 4233
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
