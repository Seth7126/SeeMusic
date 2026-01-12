using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace NatML.Types
{
	// Token: 0x0200001C RID: 28
	public class MLArrayType : MLFeatureType
	{
		// Token: 0x17000059 RID: 89
		// (get) Token: 0x0600012D RID: 301 RVA: 0x00006DDC File Offset: 0x00004FDC
		public unsafe int dims
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLArrayType.NativeMethodInfoPtr_get_dims_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x0600012E RID: 302 RVA: 0x00006E2C File Offset: 0x0000502C
		public unsafe int elementCount
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 1120580, RefRangeEnd = 1120586, XrefRangeStart = 1120562, XrefRangeEnd = 1120580, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLArrayType.NativeMethodInfoPtr_get_elementCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600012F RID: 303 RVA: 0x00006E7C File Offset: 0x0000507C
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 1120590, RefRangeEnd = 1120601, XrefRangeStart = 1120586, XrefRangeEnd = 1120590, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MLArrayType(Il2CppStructArray<int> shape, Type type, string name = null)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLArrayType>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(shape);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLArrayType.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Int32_Type_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00006F10 File Offset: 0x00005110
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1120601, XrefRangeEnd = 1120623, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MLArrayType.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00006F68 File Offset: 0x00005168
		// Note: this type is marked as 'beforefieldinit'.
		static MLArrayType()
		{
			Il2CppClassPointerStore<MLArrayType>.NativeClassPtr = IL2CPP.GetIl2CppClass("NatML.Runtime.dll", "NatML.Types", "MLArrayType");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MLArrayType>.NativeClassPtr);
			MLArrayType.NativeFieldInfoPtr_shape = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLArrayType>.NativeClassPtr, "shape");
			MLArrayType.NativeMethodInfoPtr_get_dims_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLArrayType>.NativeClassPtr, 100663386);
			MLArrayType.NativeMethodInfoPtr_get_elementCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLArrayType>.NativeClassPtr, 100663387);
			MLArrayType.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Int32_Type_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLArrayType>.NativeClassPtr, 100663388);
			MLArrayType.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLArrayType>.NativeClassPtr, 100663389);
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00006FFC File Offset: 0x000051FC
		public MLArrayType(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000133 RID: 307 RVA: 0x00007008 File Offset: 0x00005208
		// (set) Token: 0x06000134 RID: 308 RVA: 0x0000703C File Offset: 0x0000523C
		public unsafe Il2CppStructArray<int> shape
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLArrayType.NativeFieldInfoPtr_shape);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLArrayType.NativeFieldInfoPtr_shape), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040000AD RID: 173
		private static readonly IntPtr NativeFieldInfoPtr_shape;

		// Token: 0x040000AE RID: 174
		private static readonly IntPtr NativeMethodInfoPtr_get_dims_Public_get_Int32_0;

		// Token: 0x040000AF RID: 175
		private static readonly IntPtr NativeMethodInfoPtr_get_elementCount_Public_get_Int32_0;

		// Token: 0x040000B0 RID: 176
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Int32_Type_String_0;

		// Token: 0x040000B1 RID: 177
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x0200001D RID: 29
		[ObfuscatedName("NatML.Types.MLArrayType/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu3InInInUnique : Object
		{
			// Token: 0x06000135 RID: 309 RVA: 0x00007064 File Offset: 0x00005264
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu3InInInUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLArrayType.ObjectCompilerGeneratedNPrivateSealedObFu3InInInUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLArrayType.ObjectCompilerGeneratedNPrivateSealedObFu3InInInUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000136 RID: 310 RVA: 0x000070B0 File Offset: 0x000052B0
			[CallerCount(0)]
			public unsafe int _get_elementCount_b__4_0(int a, int b)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref a;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLArrayType.ObjectCompilerGeneratedNPrivateSealedObFu3InInInUnique.NativeMethodInfoPtr__get_elementCount_b__4_0_Internal_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000137 RID: 311 RVA: 0x00007128 File Offset: 0x00005328
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu3InInInUnique()
			{
				Il2CppClassPointerStore<MLArrayType.ObjectCompilerGeneratedNPrivateSealedObFu3InInInUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MLArrayType>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MLArrayType.ObjectCompilerGeneratedNPrivateSealedObFu3InInInUnique>.NativeClassPtr);
				MLArrayType.ObjectCompilerGeneratedNPrivateSealedObFu3InInInUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLArrayType.ObjectCompilerGeneratedNPrivateSealedObFu3InInInUnique>.NativeClassPtr, "<>9");
				MLArrayType.ObjectCompilerGeneratedNPrivateSealedObFu3InInInUnique.NativeFieldInfoPtr___9__4_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLArrayType.ObjectCompilerGeneratedNPrivateSealedObFu3InInInUnique>.NativeClassPtr, "<>9__4_0");
				MLArrayType.ObjectCompilerGeneratedNPrivateSealedObFu3InInInUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLArrayType.ObjectCompilerGeneratedNPrivateSealedObFu3InInInUnique>.NativeClassPtr, 100663391);
				MLArrayType.ObjectCompilerGeneratedNPrivateSealedObFu3InInInUnique.NativeMethodInfoPtr__get_elementCount_b__4_0_Internal_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLArrayType.ObjectCompilerGeneratedNPrivateSealedObFu3InInInUnique>.NativeClassPtr, 100663392);
			}

			// Token: 0x06000138 RID: 312 RVA: 0x00002833 File Offset: 0x00000A33
			public ObjectCompilerGeneratedNPrivateSealedObFu3InInInUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700005B RID: 91
			// (get) Token: 0x06000139 RID: 313 RVA: 0x000071A4 File Offset: 0x000053A4
			// (set) Token: 0x0600013A RID: 314 RVA: 0x000071CF File Offset: 0x000053CF
			public unsafe static MLArrayType.ObjectCompilerGeneratedNPrivateSealedObFu3InInInUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(MLArrayType.ObjectCompilerGeneratedNPrivateSealedObFu3InInInUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MLArrayType.ObjectCompilerGeneratedNPrivateSealedObFu3InInInUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MLArrayType.ObjectCompilerGeneratedNPrivateSealedObFu3InInInUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700005C RID: 92
			// (get) Token: 0x0600013B RID: 315 RVA: 0x000071E4 File Offset: 0x000053E4
			// (set) Token: 0x0600013C RID: 316 RVA: 0x0000720F File Offset: 0x0000540F
			public unsafe static Func<int, int, int> __9__4_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(MLArrayType.ObjectCompilerGeneratedNPrivateSealedObFu3InInInUnique.NativeFieldInfoPtr___9__4_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MLArrayType.ObjectCompilerGeneratedNPrivateSealedObFu3InInInUnique.NativeFieldInfoPtr___9__4_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040000B2 RID: 178
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040000B3 RID: 179
			private static readonly IntPtr NativeFieldInfoPtr___9__4_0;

			// Token: 0x040000B4 RID: 180
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040000B5 RID: 181
			private static readonly IntPtr NativeMethodInfoPtr__get_elementCount_b__4_0_Internal_Int32_Int32_Int32_0;
		}
	}
}
