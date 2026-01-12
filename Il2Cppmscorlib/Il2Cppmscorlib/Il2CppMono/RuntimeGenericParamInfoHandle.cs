using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;

namespace Il2CppMono
{
	// Token: 0x02000035 RID: 53
	[StructLayout(2)]
	public struct RuntimeGenericParamInfoHandle
	{
		// Token: 0x1700000B RID: 11
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x00006D1C File Offset: 0x00004F1C
		public unsafe Il2CppReferenceArray<Type> Constraints
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1187044, RefRangeEnd = 1187045, XrefRangeStart = 1187043, XrefRangeEnd = 1187044, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeGenericParamInfoHandle.NativeMethodInfoPtr_get_Constraints_Internal_get_Il2CppReferenceArray_1_Type_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Type>>(intPtr3) : null;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x00006D64 File Offset: 0x00004F64
		public unsafe GenericParameterAttributes Attributes
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1187045, RefRangeEnd = 1187047, XrefRangeStart = 1187045, XrefRangeEnd = 1187045, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeGenericParamInfoHandle.NativeMethodInfoPtr_get_Attributes_Internal_get_GenericParameterAttributes_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00006DA8 File Offset: 0x00004FA8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1187057, RefRangeEnd = 1187058, XrefRangeStart = 1187047, XrefRangeEnd = 1187057, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<Type> GetConstraints()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeGenericParamInfoHandle.NativeMethodInfoPtr_GetConstraints_Private_Il2CppReferenceArray_1_Type_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Type>>(intPtr3) : null;
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00006DF0 File Offset: 0x00004FF0
		[CallerCount(0)]
		public unsafe int GetConstraintsCount()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeGenericParamInfoHandle.NativeMethodInfoPtr_GetConstraintsCount_Private_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x00006E34 File Offset: 0x00005034
		// Note: this type is marked as 'beforefieldinit'.
		static RuntimeGenericParamInfoHandle()
		{
			Il2CppClassPointerStore<RuntimeGenericParamInfoHandle>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "Mono", "RuntimeGenericParamInfoHandle");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RuntimeGenericParamInfoHandle>.NativeClassPtr);
			RuntimeGenericParamInfoHandle.NativeFieldInfoPtr_value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeGenericParamInfoHandle>.NativeClassPtr, "value");
			RuntimeGenericParamInfoHandle.NativeMethodInfoPtr_get_Constraints_Internal_get_Il2CppReferenceArray_1_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeGenericParamInfoHandle>.NativeClassPtr, 100663405);
			RuntimeGenericParamInfoHandle.NativeMethodInfoPtr_get_Attributes_Internal_get_GenericParameterAttributes_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeGenericParamInfoHandle>.NativeClassPtr, 100663406);
			RuntimeGenericParamInfoHandle.NativeMethodInfoPtr_GetConstraints_Private_Il2CppReferenceArray_1_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeGenericParamInfoHandle>.NativeClassPtr, 100663407);
			RuntimeGenericParamInfoHandle.NativeMethodInfoPtr_GetConstraintsCount_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeGenericParamInfoHandle>.NativeClassPtr, 100663408);
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x00006EC8 File Offset: 0x000050C8
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<RuntimeGenericParamInfoHandle>.NativeClassPtr, ref this));
		}

		// Token: 0x040001D1 RID: 465
		private static readonly IntPtr NativeFieldInfoPtr_value;

		// Token: 0x040001D2 RID: 466
		private static readonly IntPtr NativeMethodInfoPtr_get_Constraints_Internal_get_Il2CppReferenceArray_1_Type_0;

		// Token: 0x040001D3 RID: 467
		private static readonly IntPtr NativeMethodInfoPtr_get_Attributes_Internal_get_GenericParameterAttributes_0;

		// Token: 0x040001D4 RID: 468
		private static readonly IntPtr NativeMethodInfoPtr_GetConstraints_Private_Il2CppReferenceArray_1_Type_0;

		// Token: 0x040001D5 RID: 469
		private static readonly IntPtr NativeMethodInfoPtr_GetConstraintsCount_Private_Int32_0;

		// Token: 0x040001D6 RID: 470
		[FieldOffset(0)]
		public IntPtr value;
	}
}
