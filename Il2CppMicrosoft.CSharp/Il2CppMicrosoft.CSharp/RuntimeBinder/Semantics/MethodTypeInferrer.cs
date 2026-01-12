using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x0200006F RID: 111
	public sealed class MethodTypeInferrer : Object
	{
		// Token: 0x06000521 RID: 1313 RVA: 0x000214C8 File Offset: 0x0001F6C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 971146, XrefRangeEnd = 971159, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Infer(ExpressionBinder binder, MethodSymbol pMethod, TypeArray pMethodFormalParameterTypes, ArgInfos pMethodArguments, out TypeArray ppInferredTypeArguments)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(binder));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pMethod);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pMethodFormalParameterTypes);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pMethodArguments);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(MethodTypeInferrer.NativeMethodInfoPtr_Infer_Public_Static_Boolean_ExpressionBinder_MethodSymbol_TypeArray_ArgInfos_byref_TypeArray_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			ppInferredTypeArguments = ((intPtr4 == 0) ? null : new TypeArray(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000522 RID: 1314 RVA: 0x0002159C File Offset: 0x0001F79C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 971213, RefRangeEnd = 971215, XrefRangeStart = 971159, XrefRangeEnd = 971213, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MethodTypeInferrer(ExpressionBinder exprBinder, TypeArray pMethodFormalParameterTypes, ArgInfos pMethodArguments, TypeArray pMethodTypeParameters)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MethodTypeInferrer>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(exprBinder));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pMethodFormalParameterTypes);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pMethodArguments);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pMethodTypeParameters);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodTypeInferrer.NativeMethodInfoPtr__ctor_Private_Void_ExpressionBinder_TypeArray_ArgInfos_TypeArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000523 RID: 1315 RVA: 0x0002164C File Offset: 0x0001F84C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 971215, XrefRangeEnd = 971219, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TypeArray GetResults()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodTypeInferrer.NativeMethodInfoPtr_GetResults_Private_TypeArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeArray>(intPtr3) : null;
		}

		// Token: 0x06000524 RID: 1316 RVA: 0x000216A4 File Offset: 0x0001F8A4
		[CallerCount(0)]
		public unsafe bool IsUnfixed(int iParam)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref iParam;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodTypeInferrer.NativeMethodInfoPtr_IsUnfixed_Private_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000525 RID: 1317 RVA: 0x00021708 File Offset: 0x0001F908
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 971219, XrefRangeEnd = 971220, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsUnfixed(TypeParameterType pParam)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pParam);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodTypeInferrer.NativeMethodInfoPtr_IsUnfixed_Private_Boolean_TypeParameterType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x00021770 File Offset: 0x0001F970
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 971220, XrefRangeEnd = 971222, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool AllFixed()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodTypeInferrer.NativeMethodInfoPtr_AllFixed_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x000217C0 File Offset: 0x0001F9C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 971222, XrefRangeEnd = 971229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddLowerBound(TypeParameterType pParam, CType pBound)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pParam);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pBound);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodTypeInferrer.NativeMethodInfoPtr_AddLowerBound_Private_Void_TypeParameterType_CType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x00021834 File Offset: 0x0001FA34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 971229, XrefRangeEnd = 971236, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddUpperBound(TypeParameterType pParam, CType pBound)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pParam);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pBound);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodTypeInferrer.NativeMethodInfoPtr_AddUpperBound_Private_Void_TypeParameterType_CType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000529 RID: 1321 RVA: 0x000218A8 File Offset: 0x0001FAA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 971236, XrefRangeEnd = 971243, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddExactBound(TypeParameterType pParam, CType pBound)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pParam);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pBound);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodTypeInferrer.NativeMethodInfoPtr_AddExactBound_Private_Void_TypeParameterType_CType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600052A RID: 1322 RVA: 0x0002191C File Offset: 0x0001FB1C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 971250, RefRangeEnd = 971254, XrefRangeStart = 971243, XrefRangeEnd = 971250, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasBound(int iParam)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref iParam;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodTypeInferrer.NativeMethodInfoPtr_HasBound_Private_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600052B RID: 1323 RVA: 0x00021980 File Offset: 0x0001FB80
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 971281, RefRangeEnd = 971283, XrefRangeStart = 971254, XrefRangeEnd = 971281, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool InferTypeArgs()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodTypeInferrer.NativeMethodInfoPtr_InferTypeArgs_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600052C RID: 1324 RVA: 0x000219D0 File Offset: 0x0001FBD0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 971286, RefRangeEnd = 971288, XrefRangeStart = 971283, XrefRangeEnd = 971286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsReallyAType(CType pType)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodTypeInferrer.NativeMethodInfoPtr_IsReallyAType_Private_Static_Boolean_CType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600052D RID: 1325 RVA: 0x00021A28 File Offset: 0x0001FC28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 971288, XrefRangeEnd = 971300, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InferTypeArgsFirstPhase()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodTypeInferrer.NativeMethodInfoPtr_InferTypeArgsFirstPhase_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600052E RID: 1326 RVA: 0x00021A6C File Offset: 0x0001FC6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 971300, XrefRangeEnd = 971315, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool InferTypeArgsSecondPhase()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodTypeInferrer.NativeMethodInfoPtr_InferTypeArgsSecondPhase_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600052F RID: 1327 RVA: 0x00021ABC File Offset: 0x0001FCBC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 971339, RefRangeEnd = 971341, XrefRangeStart = 971315, XrefRangeEnd = 971339, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MethodTypeInferrer.NewInferenceResult DoSecondPhase()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodTypeInferrer.NativeMethodInfoPtr_DoSecondPhase_Private_NewInferenceResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000530 RID: 1328 RVA: 0x00021B0C File Offset: 0x0001FD0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 971341, XrefRangeEnd = 971352, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MethodTypeInferrer.NewInferenceResult FixNondependentParameters()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodTypeInferrer.NativeMethodInfoPtr_FixNondependentParameters_Private_NewInferenceResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000531 RID: 1329 RVA: 0x00021B5C File Offset: 0x0001FD5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 971352, XrefRangeEnd = 971363, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MethodTypeInferrer.NewInferenceResult FixDependentParameters()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodTypeInferrer.NativeMethodInfoPtr_FixDependentParameters_Private_NewInferenceResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000532 RID: 1330 RVA: 0x00021BAC File Offset: 0x0001FDAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 971363, XrefRangeEnd = 971381, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitializeDependencies()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodTypeInferrer.NativeMethodInfoPtr_InitializeDependencies_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000533 RID: 1331 RVA: 0x00021BF0 File Offset: 0x0001FDF0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 971386, RefRangeEnd = 971388, XrefRangeStart = 971381, XrefRangeEnd = 971386, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool DependsOn(int iParam, int jParam)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref iParam;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref jParam;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodTypeInferrer.NativeMethodInfoPtr_DependsOn_Private_Boolean_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000534 RID: 1332 RVA: 0x00021C68 File Offset: 0x0001FE68
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 971390, RefRangeEnd = 971392, XrefRangeStart = 971388, XrefRangeEnd = 971390, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool DependsTransitivelyOn(int iParam, int jParam)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref iParam;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref jParam;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodTypeInferrer.NativeMethodInfoPtr_DependsTransitivelyOn_Private_Boolean_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x00021CE0 File Offset: 0x0001FEE0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 971401, RefRangeEnd = 971405, XrefRangeStart = 971392, XrefRangeEnd = 971401, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DeduceAllDependencies()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodTypeInferrer.NativeMethodInfoPtr_DeduceAllDependencies_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x00021D24 File Offset: 0x0001FF24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 971405, XrefRangeEnd = 971410, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool DeduceDependencies()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodTypeInferrer.NativeMethodInfoPtr_DeduceDependencies_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000537 RID: 1335 RVA: 0x00021D74 File Offset: 0x0001FF74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 971410, XrefRangeEnd = 971414, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetUnknownsToNotDependent()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodTypeInferrer.NativeMethodInfoPtr_SetUnknownsToNotDependent_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x00021DB8 File Offset: 0x0001FFB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 971414, XrefRangeEnd = 971418, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetIndirectsToUnknown()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodTypeInferrer.NativeMethodInfoPtr_SetIndirectsToUnknown_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000539 RID: 1337 RVA: 0x00021DFC File Offset: 0x0001FFFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 971418, XrefRangeEnd = 971420, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateDependenciesAfterFix(int iParam)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref iParam;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodTypeInferrer.NativeMethodInfoPtr_UpdateDependenciesAfterFix_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x00021E50 File Offset: 0x00020050
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 971423, RefRangeEnd = 971425, XrefRangeStart = 971420, XrefRangeEnd = 971423, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool DependsOnAny(int iParam)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref iParam;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodTypeInferrer.NativeMethodInfoPtr_DependsOnAny_Private_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600053B RID: 1339 RVA: 0x00021EB4 File Offset: 0x000200B4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 971428, RefRangeEnd = 971430, XrefRangeStart = 971425, XrefRangeEnd = 971428, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool AnyDependsOn(int iParam)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref iParam;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodTypeInferrer.NativeMethodInfoPtr_AnyDependsOn_Private_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600053C RID: 1340 RVA: 0x00021F18 File Offset: 0x00020118
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 971441, RefRangeEnd = 971457, XrefRangeStart = 971430, XrefRangeEnd = 971441, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ExactInference(CType pSource, CType pDest)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pSource);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pDest);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodTypeInferrer.NativeMethodInfoPtr_ExactInference_Private_Void_CType_CType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600053D RID: 1341 RVA: 0x00021F8C File Offset: 0x0002018C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 971457, XrefRangeEnd = 971469, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ExactTypeParameterInference(CType pSource, CType pDest)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pSource);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pDest);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodTypeInferrer.NativeMethodInfoPtr_ExactTypeParameterInference_Private_Boolean_CType_CType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600053E RID: 1342 RVA: 0x0002200C File Offset: 0x0002020C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 971469, XrefRangeEnd = 971472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ExactArrayInference(CType pSource, CType pDest)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pSource);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pDest);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodTypeInferrer.NativeMethodInfoPtr_ExactArrayInference_Private_Boolean_CType_CType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600053F RID: 1343 RVA: 0x0002208C File Offset: 0x0002028C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 971472, XrefRangeEnd = 971475, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ExactNullableInference(CType pSource, CType pDest)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pSource);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pDest);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodTypeInferrer.NativeMethodInfoPtr_ExactNullableInference_Private_Boolean_CType_CType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000540 RID: 1344 RVA: 0x0002210C File Offset: 0x0002030C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 971475, XrefRangeEnd = 971483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ExactConstructedInference(CType pSource, CType pDest)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pSource);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pDest);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodTypeInferrer.NativeMethodInfoPtr_ExactConstructedInference_Private_Boolean_CType_CType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000541 RID: 1345 RVA: 0x0002218C File Offset: 0x0002038C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 971483, XrefRangeEnd = 971488, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ExactTypeArgumentInference(AggregateType pSource, AggregateType pDest)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pSource);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pDest);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodTypeInferrer.NativeMethodInfoPtr_ExactTypeArgumentInference_Private_Void_AggregateType_AggregateType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000542 RID: 1346 RVA: 0x00022200 File Offset: 0x00020400
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 971506, RefRangeEnd = 971513, XrefRangeStart = 971488, XrefRangeEnd = 971506, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LowerBoundInference(CType pSource, CType pDest)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pSource);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pDest);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodTypeInferrer.NativeMethodInfoPtr_LowerBoundInference_Private_Void_CType_CType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x00022274 File Offset: 0x00020474
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 971513, XrefRangeEnd = 971525, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool LowerBoundTypeParameterInference(CType pSource, CType pDest)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pSource);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pDest);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodTypeInferrer.NativeMethodInfoPtr_LowerBoundTypeParameterInference_Private_Boolean_CType_CType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000544 RID: 1348 RVA: 0x000222F4 File Offset: 0x000204F4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 971535, RefRangeEnd = 971536, XrefRangeStart = 971525, XrefRangeEnd = 971535, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool LowerBoundArrayInference(CType pSource, CType pDest)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pSource);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pDest);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodTypeInferrer.NativeMethodInfoPtr_LowerBoundArrayInference_Private_Boolean_CType_CType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000545 RID: 1349 RVA: 0x00022374 File Offset: 0x00020574
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 971571, RefRangeEnd = 971572, XrefRangeStart = 971536, XrefRangeEnd = 971571, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool LowerBoundConstructedInference(CType pSource, CType pDest)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pSource);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pDest);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodTypeInferrer.NativeMethodInfoPtr_LowerBoundConstructedInference_Private_Boolean_CType_CType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000546 RID: 1350 RVA: 0x000223F4 File Offset: 0x000205F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 971572, XrefRangeEnd = 971576, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool LowerBoundClassInference(CType pSource, AggregateType pDest)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pSource);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pDest);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodTypeInferrer.NativeMethodInfoPtr_LowerBoundClassInference_Private_Boolean_CType_AggregateType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000547 RID: 1351 RVA: 0x00022474 File Offset: 0x00020674
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 971576, XrefRangeEnd = 971580, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool LowerBoundInterfaceInference(CType pSource, AggregateType pDest)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pSource);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pDest);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodTypeInferrer.NativeMethodInfoPtr_LowerBoundInterfaceInference_Private_Boolean_CType_AggregateType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000548 RID: 1352 RVA: 0x000224F4 File Offset: 0x000206F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 971580, XrefRangeEnd = 971598, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LowerBoundTypeArgumentInference(AggregateType pSource, AggregateType pDest)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pSource);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pDest);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodTypeInferrer.NativeMethodInfoPtr_LowerBoundTypeArgumentInference_Private_Void_AggregateType_AggregateType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000549 RID: 1353 RVA: 0x00022568 File Offset: 0x00020768
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 971616, RefRangeEnd = 971621, XrefRangeStart = 971598, XrefRangeEnd = 971616, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpperBoundInference(CType pSource, CType pDest)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pSource);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pDest);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodTypeInferrer.NativeMethodInfoPtr_UpperBoundInference_Private_Void_CType_CType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x000225DC File Offset: 0x000207DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 971621, XrefRangeEnd = 971633, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool UpperBoundTypeParameterInference(CType pSource, CType pDest)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pSource);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pDest);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodTypeInferrer.NativeMethodInfoPtr_UpperBoundTypeParameterInference_Private_Boolean_CType_CType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600054B RID: 1355 RVA: 0x0002265C File Offset: 0x0002085C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 971643, RefRangeEnd = 971644, XrefRangeStart = 971633, XrefRangeEnd = 971643, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool UpperBoundArrayInference(CType pSource, CType pDest)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pSource);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pDest);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodTypeInferrer.NativeMethodInfoPtr_UpperBoundArrayInference_Private_Boolean_CType_CType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600054C RID: 1356 RVA: 0x000226DC File Offset: 0x000208DC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 971679, RefRangeEnd = 971680, XrefRangeStart = 971644, XrefRangeEnd = 971679, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool UpperBoundConstructedInference(CType pSource, CType pDest)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pSource);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pDest);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodTypeInferrer.NativeMethodInfoPtr_UpperBoundConstructedInference_Private_Boolean_CType_CType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600054D RID: 1357 RVA: 0x0002275C File Offset: 0x0002095C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 971680, XrefRangeEnd = 971684, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool UpperBoundClassInference(AggregateType pSource, CType pDest)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pSource);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pDest);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodTypeInferrer.NativeMethodInfoPtr_UpperBoundClassInference_Private_Boolean_AggregateType_CType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600054E RID: 1358 RVA: 0x000227DC File Offset: 0x000209DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 971684, XrefRangeEnd = 971688, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool UpperBoundInterfaceInference(AggregateType pSource, CType pDest)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pSource);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pDest);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodTypeInferrer.NativeMethodInfoPtr_UpperBoundInterfaceInference_Private_Boolean_AggregateType_CType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600054F RID: 1359 RVA: 0x0002285C File Offset: 0x00020A5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 971688, XrefRangeEnd = 971706, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpperBoundTypeArgumentInference(AggregateType pSource, AggregateType pDest)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pSource);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pDest);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodTypeInferrer.NativeMethodInfoPtr_UpperBoundTypeArgumentInference_Private_Void_AggregateType_AggregateType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000550 RID: 1360 RVA: 0x000228D0 File Offset: 0x00020AD0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 971884, RefRangeEnd = 971888, XrefRangeStart = 971706, XrefRangeEnd = 971884, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Fix(int iParam)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref iParam;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodTypeInferrer.NativeMethodInfoPtr_Fix_Private_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000551 RID: 1361 RVA: 0x00022934 File Offset: 0x00020B34
		// Note: this type is marked as 'beforefieldinit'.
		static MethodTypeInferrer()
		{
			Il2CppClassPointerStore<MethodTypeInferrer>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "MethodTypeInferrer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MethodTypeInferrer>.NativeClassPtr);
			MethodTypeInferrer.NativeFieldInfoPtr__binder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MethodTypeInferrer>.NativeClassPtr, "_binder");
			MethodTypeInferrer.NativeFieldInfoPtr__pMethodTypeParameters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MethodTypeInferrer>.NativeClassPtr, "_pMethodTypeParameters");
			MethodTypeInferrer.NativeFieldInfoPtr__pMethodFormalParameterTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MethodTypeInferrer>.NativeClassPtr, "_pMethodFormalParameterTypes");
			MethodTypeInferrer.NativeFieldInfoPtr__pMethodArguments = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MethodTypeInferrer>.NativeClassPtr, "_pMethodArguments");
			MethodTypeInferrer.NativeFieldInfoPtr__pExactBounds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MethodTypeInferrer>.NativeClassPtr, "_pExactBounds");
			MethodTypeInferrer.NativeFieldInfoPtr__pUpperBounds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MethodTypeInferrer>.NativeClassPtr, "_pUpperBounds");
			MethodTypeInferrer.NativeFieldInfoPtr__pLowerBounds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MethodTypeInferrer>.NativeClassPtr, "_pLowerBounds");
			MethodTypeInferrer.NativeFieldInfoPtr__pFixedResults = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MethodTypeInferrer>.NativeClassPtr, "_pFixedResults");
			MethodTypeInferrer.NativeFieldInfoPtr__ppDependencies = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MethodTypeInferrer>.NativeClassPtr, "_ppDependencies");
			MethodTypeInferrer.NativeFieldInfoPtr__dependenciesDirty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MethodTypeInferrer>.NativeClassPtr, "_dependenciesDirty");
			MethodTypeInferrer.NativeMethodInfoPtr_Infer_Public_Static_Boolean_ExpressionBinder_MethodSymbol_TypeArray_ArgInfos_byref_TypeArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodTypeInferrer>.NativeClassPtr, 100664026);
			MethodTypeInferrer.NativeMethodInfoPtr__ctor_Private_Void_ExpressionBinder_TypeArray_ArgInfos_TypeArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodTypeInferrer>.NativeClassPtr, 100664027);
			MethodTypeInferrer.NativeMethodInfoPtr_GetResults_Private_TypeArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodTypeInferrer>.NativeClassPtr, 100664028);
			MethodTypeInferrer.NativeMethodInfoPtr_IsUnfixed_Private_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodTypeInferrer>.NativeClassPtr, 100664029);
			MethodTypeInferrer.NativeMethodInfoPtr_IsUnfixed_Private_Boolean_TypeParameterType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodTypeInferrer>.NativeClassPtr, 100664030);
			MethodTypeInferrer.NativeMethodInfoPtr_AllFixed_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodTypeInferrer>.NativeClassPtr, 100664031);
			MethodTypeInferrer.NativeMethodInfoPtr_AddLowerBound_Private_Void_TypeParameterType_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodTypeInferrer>.NativeClassPtr, 100664032);
			MethodTypeInferrer.NativeMethodInfoPtr_AddUpperBound_Private_Void_TypeParameterType_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodTypeInferrer>.NativeClassPtr, 100664033);
			MethodTypeInferrer.NativeMethodInfoPtr_AddExactBound_Private_Void_TypeParameterType_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodTypeInferrer>.NativeClassPtr, 100664034);
			MethodTypeInferrer.NativeMethodInfoPtr_HasBound_Private_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodTypeInferrer>.NativeClassPtr, 100664035);
			MethodTypeInferrer.NativeMethodInfoPtr_InferTypeArgs_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodTypeInferrer>.NativeClassPtr, 100664036);
			MethodTypeInferrer.NativeMethodInfoPtr_IsReallyAType_Private_Static_Boolean_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodTypeInferrer>.NativeClassPtr, 100664037);
			MethodTypeInferrer.NativeMethodInfoPtr_InferTypeArgsFirstPhase_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodTypeInferrer>.NativeClassPtr, 100664038);
			MethodTypeInferrer.NativeMethodInfoPtr_InferTypeArgsSecondPhase_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodTypeInferrer>.NativeClassPtr, 100664039);
			MethodTypeInferrer.NativeMethodInfoPtr_DoSecondPhase_Private_NewInferenceResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodTypeInferrer>.NativeClassPtr, 100664040);
			MethodTypeInferrer.NativeMethodInfoPtr_FixNondependentParameters_Private_NewInferenceResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodTypeInferrer>.NativeClassPtr, 100664041);
			MethodTypeInferrer.NativeMethodInfoPtr_FixDependentParameters_Private_NewInferenceResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodTypeInferrer>.NativeClassPtr, 100664042);
			MethodTypeInferrer.NativeMethodInfoPtr_InitializeDependencies_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodTypeInferrer>.NativeClassPtr, 100664043);
			MethodTypeInferrer.NativeMethodInfoPtr_DependsOn_Private_Boolean_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodTypeInferrer>.NativeClassPtr, 100664044);
			MethodTypeInferrer.NativeMethodInfoPtr_DependsTransitivelyOn_Private_Boolean_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodTypeInferrer>.NativeClassPtr, 100664045);
			MethodTypeInferrer.NativeMethodInfoPtr_DeduceAllDependencies_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodTypeInferrer>.NativeClassPtr, 100664046);
			MethodTypeInferrer.NativeMethodInfoPtr_DeduceDependencies_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodTypeInferrer>.NativeClassPtr, 100664047);
			MethodTypeInferrer.NativeMethodInfoPtr_SetUnknownsToNotDependent_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodTypeInferrer>.NativeClassPtr, 100664048);
			MethodTypeInferrer.NativeMethodInfoPtr_SetIndirectsToUnknown_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodTypeInferrer>.NativeClassPtr, 100664049);
			MethodTypeInferrer.NativeMethodInfoPtr_UpdateDependenciesAfterFix_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodTypeInferrer>.NativeClassPtr, 100664050);
			MethodTypeInferrer.NativeMethodInfoPtr_DependsOnAny_Private_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodTypeInferrer>.NativeClassPtr, 100664051);
			MethodTypeInferrer.NativeMethodInfoPtr_AnyDependsOn_Private_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodTypeInferrer>.NativeClassPtr, 100664052);
			MethodTypeInferrer.NativeMethodInfoPtr_ExactInference_Private_Void_CType_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodTypeInferrer>.NativeClassPtr, 100664053);
			MethodTypeInferrer.NativeMethodInfoPtr_ExactTypeParameterInference_Private_Boolean_CType_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodTypeInferrer>.NativeClassPtr, 100664054);
			MethodTypeInferrer.NativeMethodInfoPtr_ExactArrayInference_Private_Boolean_CType_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodTypeInferrer>.NativeClassPtr, 100664055);
			MethodTypeInferrer.NativeMethodInfoPtr_ExactNullableInference_Private_Boolean_CType_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodTypeInferrer>.NativeClassPtr, 100664056);
			MethodTypeInferrer.NativeMethodInfoPtr_ExactConstructedInference_Private_Boolean_CType_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodTypeInferrer>.NativeClassPtr, 100664057);
			MethodTypeInferrer.NativeMethodInfoPtr_ExactTypeArgumentInference_Private_Void_AggregateType_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodTypeInferrer>.NativeClassPtr, 100664058);
			MethodTypeInferrer.NativeMethodInfoPtr_LowerBoundInference_Private_Void_CType_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodTypeInferrer>.NativeClassPtr, 100664059);
			MethodTypeInferrer.NativeMethodInfoPtr_LowerBoundTypeParameterInference_Private_Boolean_CType_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodTypeInferrer>.NativeClassPtr, 100664060);
			MethodTypeInferrer.NativeMethodInfoPtr_LowerBoundArrayInference_Private_Boolean_CType_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodTypeInferrer>.NativeClassPtr, 100664061);
			MethodTypeInferrer.NativeMethodInfoPtr_LowerBoundConstructedInference_Private_Boolean_CType_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodTypeInferrer>.NativeClassPtr, 100664062);
			MethodTypeInferrer.NativeMethodInfoPtr_LowerBoundClassInference_Private_Boolean_CType_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodTypeInferrer>.NativeClassPtr, 100664063);
			MethodTypeInferrer.NativeMethodInfoPtr_LowerBoundInterfaceInference_Private_Boolean_CType_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodTypeInferrer>.NativeClassPtr, 100664064);
			MethodTypeInferrer.NativeMethodInfoPtr_LowerBoundTypeArgumentInference_Private_Void_AggregateType_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodTypeInferrer>.NativeClassPtr, 100664065);
			MethodTypeInferrer.NativeMethodInfoPtr_UpperBoundInference_Private_Void_CType_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodTypeInferrer>.NativeClassPtr, 100664066);
			MethodTypeInferrer.NativeMethodInfoPtr_UpperBoundTypeParameterInference_Private_Boolean_CType_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodTypeInferrer>.NativeClassPtr, 100664067);
			MethodTypeInferrer.NativeMethodInfoPtr_UpperBoundArrayInference_Private_Boolean_CType_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodTypeInferrer>.NativeClassPtr, 100664068);
			MethodTypeInferrer.NativeMethodInfoPtr_UpperBoundConstructedInference_Private_Boolean_CType_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodTypeInferrer>.NativeClassPtr, 100664069);
			MethodTypeInferrer.NativeMethodInfoPtr_UpperBoundClassInference_Private_Boolean_AggregateType_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodTypeInferrer>.NativeClassPtr, 100664070);
			MethodTypeInferrer.NativeMethodInfoPtr_UpperBoundInterfaceInference_Private_Boolean_AggregateType_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodTypeInferrer>.NativeClassPtr, 100664071);
			MethodTypeInferrer.NativeMethodInfoPtr_UpperBoundTypeArgumentInference_Private_Void_AggregateType_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodTypeInferrer>.NativeClassPtr, 100664072);
			MethodTypeInferrer.NativeMethodInfoPtr_Fix_Private_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodTypeInferrer>.NativeClassPtr, 100664073);
		}

		// Token: 0x06000552 RID: 1362 RVA: 0x000020F4 File Offset: 0x000002F4
		public MethodTypeInferrer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x06000553 RID: 1363 RVA: 0x00022DEC File Offset: 0x00020FEC
		// (set) Token: 0x06000554 RID: 1364 RVA: 0x00022E1E File Offset: 0x0002101E
		public ExpressionBinder _binder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodTypeInferrer.NativeFieldInfoPtr__binder);
				return new ExpressionBinder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodTypeInferrer.NativeFieldInfoPtr__binder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ExpressionBinder>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x06000555 RID: 1365 RVA: 0x00022E54 File Offset: 0x00021054
		// (set) Token: 0x06000556 RID: 1366 RVA: 0x00022E88 File Offset: 0x00021088
		public unsafe TypeArray _pMethodTypeParameters
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodTypeInferrer.NativeFieldInfoPtr__pMethodTypeParameters);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TypeArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodTypeInferrer.NativeFieldInfoPtr__pMethodTypeParameters), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x06000557 RID: 1367 RVA: 0x00022EB0 File Offset: 0x000210B0
		// (set) Token: 0x06000558 RID: 1368 RVA: 0x00022EE4 File Offset: 0x000210E4
		public unsafe TypeArray _pMethodFormalParameterTypes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodTypeInferrer.NativeFieldInfoPtr__pMethodFormalParameterTypes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TypeArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodTypeInferrer.NativeFieldInfoPtr__pMethodFormalParameterTypes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x06000559 RID: 1369 RVA: 0x00022F0C File Offset: 0x0002110C
		// (set) Token: 0x0600055A RID: 1370 RVA: 0x00022F40 File Offset: 0x00021140
		public unsafe ArgInfos _pMethodArguments
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodTypeInferrer.NativeFieldInfoPtr__pMethodArguments);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArgInfos>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodTypeInferrer.NativeFieldInfoPtr__pMethodArguments), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x0600055B RID: 1371 RVA: 0x00022F68 File Offset: 0x00021168
		// (set) Token: 0x0600055C RID: 1372 RVA: 0x00022F9C File Offset: 0x0002119C
		public unsafe Il2CppReferenceArray<List<CType>> _pExactBounds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodTypeInferrer.NativeFieldInfoPtr__pExactBounds);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<List<CType>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodTypeInferrer.NativeFieldInfoPtr__pExactBounds), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x0600055D RID: 1373 RVA: 0x00022FC4 File Offset: 0x000211C4
		// (set) Token: 0x0600055E RID: 1374 RVA: 0x00022FF8 File Offset: 0x000211F8
		public unsafe Il2CppReferenceArray<List<CType>> _pUpperBounds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodTypeInferrer.NativeFieldInfoPtr__pUpperBounds);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<List<CType>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodTypeInferrer.NativeFieldInfoPtr__pUpperBounds), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x0600055F RID: 1375 RVA: 0x00023020 File Offset: 0x00021220
		// (set) Token: 0x06000560 RID: 1376 RVA: 0x00023054 File Offset: 0x00021254
		public unsafe Il2CppReferenceArray<List<CType>> _pLowerBounds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodTypeInferrer.NativeFieldInfoPtr__pLowerBounds);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<List<CType>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodTypeInferrer.NativeFieldInfoPtr__pLowerBounds), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x06000561 RID: 1377 RVA: 0x0002307C File Offset: 0x0002127C
		// (set) Token: 0x06000562 RID: 1378 RVA: 0x000230B0 File Offset: 0x000212B0
		public unsafe Il2CppReferenceArray<CType> _pFixedResults
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodTypeInferrer.NativeFieldInfoPtr__pFixedResults);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<CType>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodTypeInferrer.NativeFieldInfoPtr__pFixedResults), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x06000563 RID: 1379 RVA: 0x000230D8 File Offset: 0x000212D8
		// (set) Token: 0x06000564 RID: 1380 RVA: 0x0002310C File Offset: 0x0002130C
		public unsafe Il2CppReferenceArray<Il2CppStructArray<MethodTypeInferrer.Dependency>> _ppDependencies
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodTypeInferrer.NativeFieldInfoPtr__ppDependencies);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppStructArray<MethodTypeInferrer.Dependency>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodTypeInferrer.NativeFieldInfoPtr__ppDependencies), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x06000565 RID: 1381 RVA: 0x00023134 File Offset: 0x00021334
		// (set) Token: 0x06000566 RID: 1382 RVA: 0x0002315C File Offset: 0x0002135C
		public unsafe bool _dependenciesDirty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodTypeInferrer.NativeFieldInfoPtr__dependenciesDirty);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodTypeInferrer.NativeFieldInfoPtr__dependenciesDirty)) = value;
			}
		}

		// Token: 0x04000644 RID: 1604
		private static readonly IntPtr NativeFieldInfoPtr__binder;

		// Token: 0x04000645 RID: 1605
		private static readonly IntPtr NativeFieldInfoPtr__pMethodTypeParameters;

		// Token: 0x04000646 RID: 1606
		private static readonly IntPtr NativeFieldInfoPtr__pMethodFormalParameterTypes;

		// Token: 0x04000647 RID: 1607
		private static readonly IntPtr NativeFieldInfoPtr__pMethodArguments;

		// Token: 0x04000648 RID: 1608
		private static readonly IntPtr NativeFieldInfoPtr__pExactBounds;

		// Token: 0x04000649 RID: 1609
		private static readonly IntPtr NativeFieldInfoPtr__pUpperBounds;

		// Token: 0x0400064A RID: 1610
		private static readonly IntPtr NativeFieldInfoPtr__pLowerBounds;

		// Token: 0x0400064B RID: 1611
		private static readonly IntPtr NativeFieldInfoPtr__pFixedResults;

		// Token: 0x0400064C RID: 1612
		private static readonly IntPtr NativeFieldInfoPtr__ppDependencies;

		// Token: 0x0400064D RID: 1613
		private static readonly IntPtr NativeFieldInfoPtr__dependenciesDirty;

		// Token: 0x0400064E RID: 1614
		private static readonly IntPtr NativeMethodInfoPtr_Infer_Public_Static_Boolean_ExpressionBinder_MethodSymbol_TypeArray_ArgInfos_byref_TypeArray_0;

		// Token: 0x0400064F RID: 1615
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_ExpressionBinder_TypeArray_ArgInfos_TypeArray_0;

		// Token: 0x04000650 RID: 1616
		private static readonly IntPtr NativeMethodInfoPtr_GetResults_Private_TypeArray_0;

		// Token: 0x04000651 RID: 1617
		private static readonly IntPtr NativeMethodInfoPtr_IsUnfixed_Private_Boolean_Int32_0;

		// Token: 0x04000652 RID: 1618
		private static readonly IntPtr NativeMethodInfoPtr_IsUnfixed_Private_Boolean_TypeParameterType_0;

		// Token: 0x04000653 RID: 1619
		private static readonly IntPtr NativeMethodInfoPtr_AllFixed_Private_Boolean_0;

		// Token: 0x04000654 RID: 1620
		private static readonly IntPtr NativeMethodInfoPtr_AddLowerBound_Private_Void_TypeParameterType_CType_0;

		// Token: 0x04000655 RID: 1621
		private static readonly IntPtr NativeMethodInfoPtr_AddUpperBound_Private_Void_TypeParameterType_CType_0;

		// Token: 0x04000656 RID: 1622
		private static readonly IntPtr NativeMethodInfoPtr_AddExactBound_Private_Void_TypeParameterType_CType_0;

		// Token: 0x04000657 RID: 1623
		private static readonly IntPtr NativeMethodInfoPtr_HasBound_Private_Boolean_Int32_0;

		// Token: 0x04000658 RID: 1624
		private static readonly IntPtr NativeMethodInfoPtr_InferTypeArgs_Private_Boolean_0;

		// Token: 0x04000659 RID: 1625
		private static readonly IntPtr NativeMethodInfoPtr_IsReallyAType_Private_Static_Boolean_CType_0;

		// Token: 0x0400065A RID: 1626
		private static readonly IntPtr NativeMethodInfoPtr_InferTypeArgsFirstPhase_Private_Void_0;

		// Token: 0x0400065B RID: 1627
		private static readonly IntPtr NativeMethodInfoPtr_InferTypeArgsSecondPhase_Private_Boolean_0;

		// Token: 0x0400065C RID: 1628
		private static readonly IntPtr NativeMethodInfoPtr_DoSecondPhase_Private_NewInferenceResult_0;

		// Token: 0x0400065D RID: 1629
		private static readonly IntPtr NativeMethodInfoPtr_FixNondependentParameters_Private_NewInferenceResult_0;

		// Token: 0x0400065E RID: 1630
		private static readonly IntPtr NativeMethodInfoPtr_FixDependentParameters_Private_NewInferenceResult_0;

		// Token: 0x0400065F RID: 1631
		private static readonly IntPtr NativeMethodInfoPtr_InitializeDependencies_Private_Void_0;

		// Token: 0x04000660 RID: 1632
		private static readonly IntPtr NativeMethodInfoPtr_DependsOn_Private_Boolean_Int32_Int32_0;

		// Token: 0x04000661 RID: 1633
		private static readonly IntPtr NativeMethodInfoPtr_DependsTransitivelyOn_Private_Boolean_Int32_Int32_0;

		// Token: 0x04000662 RID: 1634
		private static readonly IntPtr NativeMethodInfoPtr_DeduceAllDependencies_Private_Void_0;

		// Token: 0x04000663 RID: 1635
		private static readonly IntPtr NativeMethodInfoPtr_DeduceDependencies_Private_Boolean_0;

		// Token: 0x04000664 RID: 1636
		private static readonly IntPtr NativeMethodInfoPtr_SetUnknownsToNotDependent_Private_Void_0;

		// Token: 0x04000665 RID: 1637
		private static readonly IntPtr NativeMethodInfoPtr_SetIndirectsToUnknown_Private_Void_0;

		// Token: 0x04000666 RID: 1638
		private static readonly IntPtr NativeMethodInfoPtr_UpdateDependenciesAfterFix_Private_Void_Int32_0;

		// Token: 0x04000667 RID: 1639
		private static readonly IntPtr NativeMethodInfoPtr_DependsOnAny_Private_Boolean_Int32_0;

		// Token: 0x04000668 RID: 1640
		private static readonly IntPtr NativeMethodInfoPtr_AnyDependsOn_Private_Boolean_Int32_0;

		// Token: 0x04000669 RID: 1641
		private static readonly IntPtr NativeMethodInfoPtr_ExactInference_Private_Void_CType_CType_0;

		// Token: 0x0400066A RID: 1642
		private static readonly IntPtr NativeMethodInfoPtr_ExactTypeParameterInference_Private_Boolean_CType_CType_0;

		// Token: 0x0400066B RID: 1643
		private static readonly IntPtr NativeMethodInfoPtr_ExactArrayInference_Private_Boolean_CType_CType_0;

		// Token: 0x0400066C RID: 1644
		private static readonly IntPtr NativeMethodInfoPtr_ExactNullableInference_Private_Boolean_CType_CType_0;

		// Token: 0x0400066D RID: 1645
		private static readonly IntPtr NativeMethodInfoPtr_ExactConstructedInference_Private_Boolean_CType_CType_0;

		// Token: 0x0400066E RID: 1646
		private static readonly IntPtr NativeMethodInfoPtr_ExactTypeArgumentInference_Private_Void_AggregateType_AggregateType_0;

		// Token: 0x0400066F RID: 1647
		private static readonly IntPtr NativeMethodInfoPtr_LowerBoundInference_Private_Void_CType_CType_0;

		// Token: 0x04000670 RID: 1648
		private static readonly IntPtr NativeMethodInfoPtr_LowerBoundTypeParameterInference_Private_Boolean_CType_CType_0;

		// Token: 0x04000671 RID: 1649
		private static readonly IntPtr NativeMethodInfoPtr_LowerBoundArrayInference_Private_Boolean_CType_CType_0;

		// Token: 0x04000672 RID: 1650
		private static readonly IntPtr NativeMethodInfoPtr_LowerBoundConstructedInference_Private_Boolean_CType_CType_0;

		// Token: 0x04000673 RID: 1651
		private static readonly IntPtr NativeMethodInfoPtr_LowerBoundClassInference_Private_Boolean_CType_AggregateType_0;

		// Token: 0x04000674 RID: 1652
		private static readonly IntPtr NativeMethodInfoPtr_LowerBoundInterfaceInference_Private_Boolean_CType_AggregateType_0;

		// Token: 0x04000675 RID: 1653
		private static readonly IntPtr NativeMethodInfoPtr_LowerBoundTypeArgumentInference_Private_Void_AggregateType_AggregateType_0;

		// Token: 0x04000676 RID: 1654
		private static readonly IntPtr NativeMethodInfoPtr_UpperBoundInference_Private_Void_CType_CType_0;

		// Token: 0x04000677 RID: 1655
		private static readonly IntPtr NativeMethodInfoPtr_UpperBoundTypeParameterInference_Private_Boolean_CType_CType_0;

		// Token: 0x04000678 RID: 1656
		private static readonly IntPtr NativeMethodInfoPtr_UpperBoundArrayInference_Private_Boolean_CType_CType_0;

		// Token: 0x04000679 RID: 1657
		private static readonly IntPtr NativeMethodInfoPtr_UpperBoundConstructedInference_Private_Boolean_CType_CType_0;

		// Token: 0x0400067A RID: 1658
		private static readonly IntPtr NativeMethodInfoPtr_UpperBoundClassInference_Private_Boolean_AggregateType_CType_0;

		// Token: 0x0400067B RID: 1659
		private static readonly IntPtr NativeMethodInfoPtr_UpperBoundInterfaceInference_Private_Boolean_AggregateType_CType_0;

		// Token: 0x0400067C RID: 1660
		private static readonly IntPtr NativeMethodInfoPtr_UpperBoundTypeArgumentInference_Private_Void_AggregateType_AggregateType_0;

		// Token: 0x0400067D RID: 1661
		private static readonly IntPtr NativeMethodInfoPtr_Fix_Private_Boolean_Int32_0;

		// Token: 0x02000070 RID: 112
		public enum NewInferenceResult
		{
			// Token: 0x0400067F RID: 1663
			InferenceFailed,
			// Token: 0x04000680 RID: 1664
			MadeProgress,
			// Token: 0x04000681 RID: 1665
			NoProgress,
			// Token: 0x04000682 RID: 1666
			Success
		}

		// Token: 0x02000071 RID: 113
		[Flags]
		public enum Dependency
		{
			// Token: 0x04000684 RID: 1668
			Unknown = 0,
			// Token: 0x04000685 RID: 1669
			NotDependent = 1,
			// Token: 0x04000686 RID: 1670
			DependsMask = 16,
			// Token: 0x04000687 RID: 1671
			Indirect = 18
		}
	}
}
