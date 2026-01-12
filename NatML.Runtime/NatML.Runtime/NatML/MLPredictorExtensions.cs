using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;

namespace NatML
{
	// Token: 0x02000017 RID: 23
	public static class MLPredictorExtensions : Object
	{
		// Token: 0x0600010B RID: 267 RVA: 0x000065BC File Offset: 0x000047BC
		[CallerCount(19)]
		[CachedScanResults(RefRangeStart = 19775, RefRangeEnd = 19794, XrefRangeStart = 19775, XrefRangeEnd = 19794, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MLAsyncPredictor<TOutput> ToAsync<TOutput>(this IMLPredictor<TOutput> predictor)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(predictor);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLPredictorExtensions.MethodInfoStoreGeneric_ToAsync_Public_Static_MLAsyncPredictor_1_TOutput_IMLPredictor_1_TOutput_0<TOutput>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MLAsyncPredictor<TOutput>>(intPtr3) : null;
			}
		}

		// Token: 0x0600010C RID: 268 RVA: 0x0000661A File Offset: 0x0000481A
		// Note: this type is marked as 'beforefieldinit'.
		static MLPredictorExtensions()
		{
			Il2CppClassPointerStore<MLPredictorExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("NatML.Runtime.dll", "NatML", "MLPredictorExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MLPredictorExtensions>.NativeClassPtr);
			MLPredictorExtensions.NativeMethodInfoPtr_ToAsync_Public_Static_MLAsyncPredictor_1_TOutput_IMLPredictor_1_TOutput_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLPredictorExtensions>.NativeClassPtr, 100663378);
		}

		// Token: 0x0600010D RID: 269 RVA: 0x00002833 File Offset: 0x00000A33
		public MLPredictorExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400009C RID: 156
		private static readonly IntPtr NativeMethodInfoPtr_ToAsync_Public_Static_MLAsyncPredictor_1_TOutput_IMLPredictor_1_TOutput_0;

		// Token: 0x02000018 RID: 24
		private sealed class MethodInfoStoreGeneric_ToAsync_Public_Static_MLAsyncPredictor_1_TOutput_IMLPredictor_1_TOutput_0<TOutput>
		{
			// Token: 0x0400009D RID: 157
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(MLPredictorExtensions.NativeMethodInfoPtr_ToAsync_Public_Static_MLAsyncPredictor_1_TOutput_IMLPredictor_1_TOutput_0, Il2CppClassPointerStore<MLPredictorExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TOutput>.NativeClassPtr)) }))));
		}
	}
}
