using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x020001CD RID: 461
	public sealed class InstructionArray : ValueType
	{
		// Token: 0x06001043 RID: 4163 RVA: 0x0005CE4C File Offset: 0x0005B04C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 862543, XrefRangeEnd = 862547, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe InstructionArray(int maxStackDepth, int maxContinuationDepth, Il2CppReferenceArray<Instruction> instructions, Il2CppReferenceArray<Object> objects, Il2CppStructArray<RuntimeLabel> labels, List<KeyValuePair<int, Object>> debugCookies)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InstructionArray>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref maxStackDepth;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxContinuationDepth;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(instructions);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(objects);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(labels);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(debugCookies);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionArray.NativeMethodInfoPtr__ctor_Internal_Void_Int32_Int32_Il2CppReferenceArray_1_Instruction_Il2CppReferenceArray_1_Object_Il2CppStructArray_1_RuntimeLabel_List_1_KeyValuePair_2_Int32_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001044 RID: 4164 RVA: 0x0005CF24 File Offset: 0x0005B124
		// Note: this type is marked as 'beforefieldinit'.
		static InstructionArray()
		{
			Il2CppClassPointerStore<InstructionArray>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "InstructionArray");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InstructionArray>.NativeClassPtr);
			InstructionArray.NativeFieldInfoPtr_MaxStackDepth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InstructionArray>.NativeClassPtr, "MaxStackDepth");
			InstructionArray.NativeFieldInfoPtr_MaxContinuationDepth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InstructionArray>.NativeClassPtr, "MaxContinuationDepth");
			InstructionArray.NativeFieldInfoPtr_Instructions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InstructionArray>.NativeClassPtr, "Instructions");
			InstructionArray.NativeFieldInfoPtr_Objects = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InstructionArray>.NativeClassPtr, "Objects");
			InstructionArray.NativeFieldInfoPtr_Labels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InstructionArray>.NativeClassPtr, "Labels");
			InstructionArray.NativeFieldInfoPtr_DebugCookies = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InstructionArray>.NativeClassPtr, "DebugCookies");
			InstructionArray.NativeMethodInfoPtr__ctor_Internal_Void_Int32_Int32_Il2CppReferenceArray_1_Instruction_Il2CppReferenceArray_1_Object_Il2CppStructArray_1_RuntimeLabel_List_1_KeyValuePair_2_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionArray>.NativeClassPtr, 100665360);
		}

		// Token: 0x06001045 RID: 4165 RVA: 0x0001C4B6 File Offset: 0x0001A6B6
		public InstructionArray(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06001046 RID: 4166 RVA: 0x0005CFE0 File Offset: 0x0005B1E0
		public InstructionArray()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InstructionArray>.NativeClassPtr))
		{
		}

		// Token: 0x1700045B RID: 1115
		// (get) Token: 0x06001047 RID: 4167 RVA: 0x0005CFF4 File Offset: 0x0005B1F4
		// (set) Token: 0x06001048 RID: 4168 RVA: 0x0005D01C File Offset: 0x0005B21C
		public unsafe int MaxStackDepth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstructionArray.NativeFieldInfoPtr_MaxStackDepth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstructionArray.NativeFieldInfoPtr_MaxStackDepth)) = value;
			}
		}

		// Token: 0x1700045C RID: 1116
		// (get) Token: 0x06001049 RID: 4169 RVA: 0x0005D040 File Offset: 0x0005B240
		// (set) Token: 0x0600104A RID: 4170 RVA: 0x0005D068 File Offset: 0x0005B268
		public unsafe int MaxContinuationDepth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstructionArray.NativeFieldInfoPtr_MaxContinuationDepth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstructionArray.NativeFieldInfoPtr_MaxContinuationDepth)) = value;
			}
		}

		// Token: 0x1700045D RID: 1117
		// (get) Token: 0x0600104B RID: 4171 RVA: 0x0005D08C File Offset: 0x0005B28C
		// (set) Token: 0x0600104C RID: 4172 RVA: 0x0005D0C0 File Offset: 0x0005B2C0
		public unsafe Il2CppReferenceArray<Instruction> Instructions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstructionArray.NativeFieldInfoPtr_Instructions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Instruction>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstructionArray.NativeFieldInfoPtr_Instructions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700045E RID: 1118
		// (get) Token: 0x0600104D RID: 4173 RVA: 0x0005D0E8 File Offset: 0x0005B2E8
		// (set) Token: 0x0600104E RID: 4174 RVA: 0x0005D11C File Offset: 0x0005B31C
		public unsafe Il2CppReferenceArray<Object> Objects
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstructionArray.NativeFieldInfoPtr_Objects);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstructionArray.NativeFieldInfoPtr_Objects), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700045F RID: 1119
		// (get) Token: 0x0600104F RID: 4175 RVA: 0x0005D144 File Offset: 0x0005B344
		// (set) Token: 0x06001050 RID: 4176 RVA: 0x0005D178 File Offset: 0x0005B378
		public unsafe Il2CppStructArray<RuntimeLabel> Labels
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstructionArray.NativeFieldInfoPtr_Labels);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<RuntimeLabel>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstructionArray.NativeFieldInfoPtr_Labels), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000460 RID: 1120
		// (get) Token: 0x06001051 RID: 4177 RVA: 0x0005D1A0 File Offset: 0x0005B3A0
		// (set) Token: 0x06001052 RID: 4178 RVA: 0x0005D1D4 File Offset: 0x0005B3D4
		public unsafe List<KeyValuePair<int, Object>> DebugCookies
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstructionArray.NativeFieldInfoPtr_DebugCookies);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<KeyValuePair<int, Object>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstructionArray.NativeFieldInfoPtr_DebugCookies), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000B4F RID: 2895
		private static readonly IntPtr NativeFieldInfoPtr_MaxStackDepth;

		// Token: 0x04000B50 RID: 2896
		private static readonly IntPtr NativeFieldInfoPtr_MaxContinuationDepth;

		// Token: 0x04000B51 RID: 2897
		private static readonly IntPtr NativeFieldInfoPtr_Instructions;

		// Token: 0x04000B52 RID: 2898
		private static readonly IntPtr NativeFieldInfoPtr_Objects;

		// Token: 0x04000B53 RID: 2899
		private static readonly IntPtr NativeFieldInfoPtr_Labels;

		// Token: 0x04000B54 RID: 2900
		private static readonly IntPtr NativeFieldInfoPtr_DebugCookies;

		// Token: 0x04000B55 RID: 2901
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int32_Int32_Il2CppReferenceArray_1_Instruction_Il2CppReferenceArray_1_Object_Il2CppStructArray_1_RuntimeLabel_List_1_KeyValuePair_2_Int32_Object_0;

		// Token: 0x020001CE RID: 462
		public sealed class DebugView : Object
		{
			// Token: 0x06001053 RID: 4179 RVA: 0x0005D1FC File Offset: 0x0005B3FC
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 862533, RefRangeEnd = 862534, XrefRangeStart = 862525, XrefRangeEnd = 862533, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DebugView(InstructionArray array)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InstructionArray.DebugView>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(array));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionArray.DebugView.NativeMethodInfoPtr__ctor_Public_Void_InstructionArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001054 RID: 4180 RVA: 0x0005D264 File Offset: 0x0005B464
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 862542, RefRangeEnd = 862543, XrefRangeStart = 862534, XrefRangeEnd = 862542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Il2CppReferenceArray<InstructionList.DebugView.InstructionView> GetInstructionViews(bool includeDebugCookies = false)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref includeDebugCookies;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionArray.DebugView.NativeMethodInfoPtr_GetInstructionViews_Public_Il2CppReferenceArray_1_InstructionView_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<InstructionList.DebugView.InstructionView>>(intPtr3) : null;
				}
			}

			// Token: 0x06001055 RID: 4181 RVA: 0x0005D2CC File Offset: 0x0005B4CC
			[CallerCount(0)]
			public unsafe int _GetInstructionViews_b__4_0(int index)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstructionArray.DebugView.NativeMethodInfoPtr__GetInstructionViews_b__4_0_Private_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001056 RID: 4182 RVA: 0x0005D330 File Offset: 0x0005B530
			// Note: this type is marked as 'beforefieldinit'.
			static DebugView()
			{
				Il2CppClassPointerStore<InstructionArray.DebugView>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<InstructionArray>.NativeClassPtr, "DebugView");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InstructionArray.DebugView>.NativeClassPtr);
				InstructionArray.DebugView.NativeFieldInfoPtr__array = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InstructionArray.DebugView>.NativeClassPtr, "_array");
				InstructionArray.DebugView.NativeMethodInfoPtr__ctor_Public_Void_InstructionArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionArray.DebugView>.NativeClassPtr, 100665361);
				InstructionArray.DebugView.NativeMethodInfoPtr_GetInstructionViews_Public_Il2CppReferenceArray_1_InstructionView_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionArray.DebugView>.NativeClassPtr, 100665362);
				InstructionArray.DebugView.NativeMethodInfoPtr__GetInstructionViews_b__4_0_Private_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstructionArray.DebugView>.NativeClassPtr, 100665363);
			}

			// Token: 0x06001057 RID: 4183 RVA: 0x00002075 File Offset: 0x00000275
			public DebugView(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000461 RID: 1121
			// (get) Token: 0x06001058 RID: 4184 RVA: 0x0005D3AC File Offset: 0x0005B5AC
			// (set) Token: 0x06001059 RID: 4185 RVA: 0x0005D3DE File Offset: 0x0005B5DE
			public InstructionArray _array
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstructionArray.DebugView.NativeFieldInfoPtr__array);
					return new InstructionArray(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<InstructionArray>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstructionArray.DebugView.NativeFieldInfoPtr__array), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<InstructionArray>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x04000B56 RID: 2902
			private static readonly IntPtr NativeFieldInfoPtr__array;

			// Token: 0x04000B57 RID: 2903
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_InstructionArray_0;

			// Token: 0x04000B58 RID: 2904
			private static readonly IntPtr NativeMethodInfoPtr_GetInstructionViews_Public_Il2CppReferenceArray_1_InstructionView_Boolean_0;

			// Token: 0x04000B59 RID: 2905
			private static readonly IntPtr NativeMethodInfoPtr__GetInstructionViews_b__4_0_Private_Int32_Int32_0;
		}
	}
}
