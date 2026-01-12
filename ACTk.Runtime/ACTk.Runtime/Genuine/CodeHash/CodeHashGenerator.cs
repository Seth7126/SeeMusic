using System;
using CodeStage.AntiCheat.Common;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using UnityEngine;

namespace CodeStage.AntiCheat.Genuine.CodeHash
{
	// Token: 0x0200002C RID: 44
	public class CodeHashGenerator : KeepAliveBehaviour<CodeHashGenerator>
	{
		// Token: 0x06000406 RID: 1030 RVA: 0x00019A10 File Offset: 0x00017C10
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1098060, RefRangeEnd = 1098063, XrefRangeStart = 1098053, XrefRangeEnd = 1098060, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void add_HashGenerated(HashGeneratorResultHandler value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodeHashGenerator.NativeMethodInfoPtr_add_HashGenerated_Public_Static_add_Void_HashGeneratorResultHandler_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x00019A5C File Offset: 0x00017C5C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1098070, RefRangeEnd = 1098071, XrefRangeStart = 1098063, XrefRangeEnd = 1098070, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void remove_HashGenerated(HashGeneratorResultHandler value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodeHashGenerator.NativeMethodInfoPtr_remove_HashGenerated_Public_Static_rem_Void_HashGeneratorResultHandler_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000408 RID: 1032 RVA: 0x00019AA8 File Offset: 0x00017CA8
		// (set) Token: 0x06000409 RID: 1033 RVA: 0x00019B00 File Offset: 0x00017D00
		public unsafe virtual HashGeneratorResult LastResult
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodeHashGenerator.NativeMethodInfoPtr_get_LastResult_Public_Virtual_Final_New_get_HashGeneratorResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<HashGeneratorResult>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodeHashGenerator.NativeMethodInfoPtr_set_LastResult_Private_set_Void_HashGeneratorResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600040A RID: 1034 RVA: 0x00019B5C File Offset: 0x00017D5C
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsTargetPlatformCompatible()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodeHashGenerator.NativeMethodInfoPtr_IsTargetPlatformCompatible_Public_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600040B RID: 1035 RVA: 0x00019BA0 File Offset: 0x00017DA0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1098074, RefRangeEnd = 1098076, XrefRangeStart = 1098071, XrefRangeEnd = 1098074, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CodeHashGenerator AddToSceneOrGetExisting()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodeHashGenerator.NativeMethodInfoPtr_AddToSceneOrGetExisting_Public_Static_CodeHashGenerator_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<CodeHashGenerator>(intPtr3) : null;
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x00019BE8 File Offset: 0x00017DE8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1098092, RefRangeEnd = 1098096, XrefRangeStart = 1098076, XrefRangeEnd = 1098092, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ICodeHashGenerator Generate()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodeHashGenerator.NativeMethodInfoPtr_Generate_Public_Static_ICodeHashGenerator_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICodeHashGenerator>(intPtr3) : null;
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x0600040D RID: 1037 RVA: 0x00019C30 File Offset: 0x00017E30
		public unsafe virtual bool IsBusy
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1098096, RefRangeEnd = 1098100, XrefRangeStart = 1098096, XrefRangeEnd = 1098096, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodeHashGenerator.NativeMethodInfoPtr_get_IsBusy_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x00019C80 File Offset: 0x00017E80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1098100, XrefRangeEnd = 1098208, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<FileFilter> GetFileFiltersAndroid(bool il2Cpp)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref il2Cpp;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodeHashGenerator.NativeMethodInfoPtr_GetFileFiltersAndroid_Internal_Static_Il2CppReferenceArray_1_FileFilter_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<FileFilter>>(intPtr3) : null;
			}
		}

		// Token: 0x0600040F RID: 1039 RVA: 0x00019CDC File Offset: 0x00017EDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1098208, XrefRangeEnd = 1098238, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<FileFilter> GetFileFiltersStandaloneWindows(bool il2Cpp)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref il2Cpp;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodeHashGenerator.NativeMethodInfoPtr_GetFileFiltersStandaloneWindows_Internal_Static_Il2CppReferenceArray_1_FileFilter_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<FileFilter>>(intPtr3) : null;
			}
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x00019D38 File Offset: 0x00017F38
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1098092, RefRangeEnd = 1098096, XrefRangeStart = 1098092, XrefRangeEnd = 1098096, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual ICodeHashGenerator CodeStage_AntiCheat_Genuine_CodeHash_ICodeHashGenerator_Generate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodeHashGenerator.NativeMethodInfoPtr_CodeStage_AntiCheat_Genuine_CodeHash_ICodeHashGenerator_Generate_Private_Virtual_Final_New_ICodeHashGenerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICodeHashGenerator>(intPtr3) : null;
		}

		// Token: 0x06000411 RID: 1041 RVA: 0x00019D90 File Offset: 0x00017F90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1098238, XrefRangeEnd = 1098245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CodeHashGenerator.NativeMethodInfoPtr_OnDestroy_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x00019DE0 File Offset: 0x00017FE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1098245, XrefRangeEnd = 1098247, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string GetComponentName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CodeHashGenerator.NativeMethodInfoPtr_GetComponentName_Protected_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x00019E38 File Offset: 0x00018038
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1098247, XrefRangeEnd = 1098260, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ICodeHashGenerator GenerateInternal()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodeHashGenerator.NativeMethodInfoPtr_GenerateInternal_Private_ICodeHashGenerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICodeHashGenerator>(intPtr3) : null;
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x00019E90 File Offset: 0x00018090
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1098260, XrefRangeEnd = 1098265, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator CalculationAwaiter()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodeHashGenerator.NativeMethodInfoPtr_CalculationAwaiter_Private_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06000415 RID: 1045 RVA: 0x00019EE8 File Offset: 0x000180E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1098265, XrefRangeEnd = 1098274, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CodeHashGenerator()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CodeHashGenerator>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodeHashGenerator.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x00019F34 File Offset: 0x00018134
		// Note: this type is marked as 'beforefieldinit'.
		static CodeHashGenerator()
		{
			Il2CppClassPointerStore<CodeHashGenerator>.NativeClassPtr = IL2CPP.GetIl2CppClass("ACTk.Runtime.dll", "CodeStage.AntiCheat.Genuine.CodeHash", "CodeHashGenerator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CodeHashGenerator>.NativeClassPtr);
			CodeHashGenerator.NativeFieldInfoPtr_HashGenerated = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodeHashGenerator>.NativeClassPtr, "HashGenerated");
			CodeHashGenerator.NativeFieldInfoPtr_field_Private_HashGeneratorResult_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodeHashGenerator>.NativeClassPtr, "<LastResult>k__BackingField");
			CodeHashGenerator.NativeFieldInfoPtr_cachedWaitForSeconds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodeHashGenerator>.NativeClassPtr, "cachedWaitForSeconds");
			CodeHashGenerator.NativeFieldInfoPtr_currentWorker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodeHashGenerator>.NativeClassPtr, "currentWorker");
			CodeHashGenerator.NativeMethodInfoPtr_add_HashGenerated_Public_Static_add_Void_HashGeneratorResultHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodeHashGenerator>.NativeClassPtr, 100664127);
			CodeHashGenerator.NativeMethodInfoPtr_remove_HashGenerated_Public_Static_rem_Void_HashGeneratorResultHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodeHashGenerator>.NativeClassPtr, 100664128);
			CodeHashGenerator.NativeMethodInfoPtr_get_LastResult_Public_Virtual_Final_New_get_HashGeneratorResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodeHashGenerator>.NativeClassPtr, 100664129);
			CodeHashGenerator.NativeMethodInfoPtr_set_LastResult_Private_set_Void_HashGeneratorResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodeHashGenerator>.NativeClassPtr, 100664130);
			CodeHashGenerator.NativeMethodInfoPtr_IsTargetPlatformCompatible_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodeHashGenerator>.NativeClassPtr, 100664131);
			CodeHashGenerator.NativeMethodInfoPtr_AddToSceneOrGetExisting_Public_Static_CodeHashGenerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodeHashGenerator>.NativeClassPtr, 100664132);
			CodeHashGenerator.NativeMethodInfoPtr_Generate_Public_Static_ICodeHashGenerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodeHashGenerator>.NativeClassPtr, 100664133);
			CodeHashGenerator.NativeMethodInfoPtr_get_IsBusy_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodeHashGenerator>.NativeClassPtr, 100664134);
			CodeHashGenerator.NativeMethodInfoPtr_GetFileFiltersAndroid_Internal_Static_Il2CppReferenceArray_1_FileFilter_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodeHashGenerator>.NativeClassPtr, 100664135);
			CodeHashGenerator.NativeMethodInfoPtr_GetFileFiltersStandaloneWindows_Internal_Static_Il2CppReferenceArray_1_FileFilter_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodeHashGenerator>.NativeClassPtr, 100664136);
			CodeHashGenerator.NativeMethodInfoPtr_CodeStage_AntiCheat_Genuine_CodeHash_ICodeHashGenerator_Generate_Private_Virtual_Final_New_ICodeHashGenerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodeHashGenerator>.NativeClassPtr, 100664137);
			CodeHashGenerator.NativeMethodInfoPtr_OnDestroy_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodeHashGenerator>.NativeClassPtr, 100664138);
			CodeHashGenerator.NativeMethodInfoPtr_GetComponentName_Protected_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodeHashGenerator>.NativeClassPtr, 100664139);
			CodeHashGenerator.NativeMethodInfoPtr_GenerateInternal_Private_ICodeHashGenerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodeHashGenerator>.NativeClassPtr, 100664140);
			CodeHashGenerator.NativeMethodInfoPtr_CalculationAwaiter_Private_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodeHashGenerator>.NativeClassPtr, 100664141);
			CodeHashGenerator.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodeHashGenerator>.NativeClassPtr, 100664142);
		}

		// Token: 0x06000417 RID: 1047 RVA: 0x0001A0F4 File Offset: 0x000182F4
		public CodeHashGenerator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000418 RID: 1048 RVA: 0x0001A100 File Offset: 0x00018300
		// (set) Token: 0x06000419 RID: 1049 RVA: 0x0001A12B File Offset: 0x0001832B
		public unsafe static HashGeneratorResultHandler HashGenerated
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CodeHashGenerator.NativeFieldInfoPtr_HashGenerated, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashGeneratorResultHandler>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CodeHashGenerator.NativeFieldInfoPtr_HashGenerated, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x0600041A RID: 1050 RVA: 0x0001A140 File Offset: 0x00018340
		// (set) Token: 0x0600041B RID: 1051 RVA: 0x0001A174 File Offset: 0x00018374
		public unsafe HashGeneratorResult field_Private_HashGeneratorResult_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodeHashGenerator.NativeFieldInfoPtr_field_Private_HashGeneratorResult_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashGeneratorResult>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodeHashGenerator.NativeFieldInfoPtr_field_Private_HashGeneratorResult_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x0600041C RID: 1052 RVA: 0x0001A19C File Offset: 0x0001839C
		// (set) Token: 0x0600041D RID: 1053 RVA: 0x0001A1D0 File Offset: 0x000183D0
		public unsafe WaitForSeconds cachedWaitForSeconds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodeHashGenerator.NativeFieldInfoPtr_cachedWaitForSeconds);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WaitForSeconds>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodeHashGenerator.NativeFieldInfoPtr_cachedWaitForSeconds), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x0600041E RID: 1054 RVA: 0x0001A1F8 File Offset: 0x000183F8
		// (set) Token: 0x0600041F RID: 1055 RVA: 0x0001A22C File Offset: 0x0001842C
		public unsafe BaseWorker currentWorker
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodeHashGenerator.NativeFieldInfoPtr_currentWorker);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BaseWorker>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodeHashGenerator.NativeFieldInfoPtr_currentWorker), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000476 RID: 1142
		private static readonly IntPtr NativeFieldInfoPtr_HashGenerated;

		// Token: 0x04000477 RID: 1143
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_HashGeneratorResult_0;

		// Token: 0x04000478 RID: 1144
		private static readonly IntPtr NativeFieldInfoPtr_cachedWaitForSeconds;

		// Token: 0x04000479 RID: 1145
		private static readonly IntPtr NativeFieldInfoPtr_currentWorker;

		// Token: 0x0400047A RID: 1146
		private static readonly IntPtr NativeMethodInfoPtr_add_HashGenerated_Public_Static_add_Void_HashGeneratorResultHandler_0;

		// Token: 0x0400047B RID: 1147
		private static readonly IntPtr NativeMethodInfoPtr_remove_HashGenerated_Public_Static_rem_Void_HashGeneratorResultHandler_0;

		// Token: 0x0400047C RID: 1148
		private static readonly IntPtr NativeMethodInfoPtr_get_LastResult_Public_Virtual_Final_New_get_HashGeneratorResult_0;

		// Token: 0x0400047D RID: 1149
		private static readonly IntPtr NativeMethodInfoPtr_set_LastResult_Private_set_Void_HashGeneratorResult_0;

		// Token: 0x0400047E RID: 1150
		private static readonly IntPtr NativeMethodInfoPtr_IsTargetPlatformCompatible_Public_Static_Boolean_0;

		// Token: 0x0400047F RID: 1151
		private static readonly IntPtr NativeMethodInfoPtr_AddToSceneOrGetExisting_Public_Static_CodeHashGenerator_0;

		// Token: 0x04000480 RID: 1152
		private static readonly IntPtr NativeMethodInfoPtr_Generate_Public_Static_ICodeHashGenerator_0;

		// Token: 0x04000481 RID: 1153
		private static readonly IntPtr NativeMethodInfoPtr_get_IsBusy_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04000482 RID: 1154
		private static readonly IntPtr NativeMethodInfoPtr_GetFileFiltersAndroid_Internal_Static_Il2CppReferenceArray_1_FileFilter_Boolean_0;

		// Token: 0x04000483 RID: 1155
		private static readonly IntPtr NativeMethodInfoPtr_GetFileFiltersStandaloneWindows_Internal_Static_Il2CppReferenceArray_1_FileFilter_Boolean_0;

		// Token: 0x04000484 RID: 1156
		private static readonly IntPtr NativeMethodInfoPtr_CodeStage_AntiCheat_Genuine_CodeHash_ICodeHashGenerator_Generate_Private_Virtual_Final_New_ICodeHashGenerator_0;

		// Token: 0x04000485 RID: 1157
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Protected_Virtual_Void_0;

		// Token: 0x04000486 RID: 1158
		private static readonly IntPtr NativeMethodInfoPtr_GetComponentName_Protected_Virtual_String_0;

		// Token: 0x04000487 RID: 1159
		private static readonly IntPtr NativeMethodInfoPtr_GenerateInternal_Private_ICodeHashGenerator_0;

		// Token: 0x04000488 RID: 1160
		private static readonly IntPtr NativeMethodInfoPtr_CalculationAwaiter_Private_IEnumerator_0;

		// Token: 0x04000489 RID: 1161
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200002D RID: 45
		[ObfuscatedName("CodeStage.AntiCheat.Genuine.CodeHash.CodeHashGenerator/<CalculationAwaiter>d__20")]
		public sealed class _CalculationAwaiter_d__20 : global::Il2CppSystem.Object
		{
			// Token: 0x06000420 RID: 1056 RVA: 0x0001A254 File Offset: 0x00018454
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _CalculationAwaiter_d__20(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CodeHashGenerator._CalculationAwaiter_d__20>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodeHashGenerator._CalculationAwaiter_d__20.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000421 RID: 1057 RVA: 0x0001A2B4 File Offset: 0x000184B4
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodeHashGenerator._CalculationAwaiter_d__20.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000422 RID: 1058 RVA: 0x0001A2F8 File Offset: 0x000184F8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1098045, XrefRangeEnd = 1098047, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodeHashGenerator._CalculationAwaiter_d__20.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x17000067 RID: 103
			// (get) Token: 0x06000423 RID: 1059 RVA: 0x0001A348 File Offset: 0x00018548
			public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodeHashGenerator._CalculationAwaiter_d__20.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000424 RID: 1060 RVA: 0x0001A3A0 File Offset: 0x000185A0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1098047, XrefRangeEnd = 1098053, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodeHashGenerator._CalculationAwaiter_d__20.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000068 RID: 104
			// (get) Token: 0x06000425 RID: 1061 RVA: 0x0001A3E4 File Offset: 0x000185E4
			public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodeHashGenerator._CalculationAwaiter_d__20.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000426 RID: 1062 RVA: 0x0001A43C File Offset: 0x0001863C
			// Note: this type is marked as 'beforefieldinit'.
			static _CalculationAwaiter_d__20()
			{
				Il2CppClassPointerStore<CodeHashGenerator._CalculationAwaiter_d__20>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CodeHashGenerator>.NativeClassPtr, "<CalculationAwaiter>d__20");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CodeHashGenerator._CalculationAwaiter_d__20>.NativeClassPtr);
				CodeHashGenerator._CalculationAwaiter_d__20.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodeHashGenerator._CalculationAwaiter_d__20>.NativeClassPtr, "<>1__state");
				CodeHashGenerator._CalculationAwaiter_d__20.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodeHashGenerator._CalculationAwaiter_d__20>.NativeClassPtr, "<>2__current");
				CodeHashGenerator._CalculationAwaiter_d__20.NativeFieldInfoPtr_field_Public_CodeHashGenerator_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodeHashGenerator._CalculationAwaiter_d__20>.NativeClassPtr, "<>4__this");
				CodeHashGenerator._CalculationAwaiter_d__20.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodeHashGenerator._CalculationAwaiter_d__20>.NativeClassPtr, 100664143);
				CodeHashGenerator._CalculationAwaiter_d__20.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodeHashGenerator._CalculationAwaiter_d__20>.NativeClassPtr, 100664144);
				CodeHashGenerator._CalculationAwaiter_d__20.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodeHashGenerator._CalculationAwaiter_d__20>.NativeClassPtr, 100664145);
				CodeHashGenerator._CalculationAwaiter_d__20.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodeHashGenerator._CalculationAwaiter_d__20>.NativeClassPtr, 100664146);
				CodeHashGenerator._CalculationAwaiter_d__20.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodeHashGenerator._CalculationAwaiter_d__20>.NativeClassPtr, 100664147);
				CodeHashGenerator._CalculationAwaiter_d__20.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodeHashGenerator._CalculationAwaiter_d__20>.NativeClassPtr, 100664148);
			}

			// Token: 0x06000427 RID: 1063 RVA: 0x0000222C File Offset: 0x0000042C
			public _CalculationAwaiter_d__20(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000064 RID: 100
			// (get) Token: 0x06000428 RID: 1064 RVA: 0x0001A51C File Offset: 0x0001871C
			// (set) Token: 0x06000429 RID: 1065 RVA: 0x0001A544 File Offset: 0x00018744
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodeHashGenerator._CalculationAwaiter_d__20.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodeHashGenerator._CalculationAwaiter_d__20.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x17000065 RID: 101
			// (get) Token: 0x0600042A RID: 1066 RVA: 0x0001A568 File Offset: 0x00018768
			// (set) Token: 0x0600042B RID: 1067 RVA: 0x0001A59C File Offset: 0x0001879C
			public unsafe global::Il2CppSystem.Object field_Private_Object_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodeHashGenerator._CalculationAwaiter_d__20.NativeFieldInfoPtr_field_Private_Object_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodeHashGenerator._CalculationAwaiter_d__20.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000066 RID: 102
			// (get) Token: 0x0600042C RID: 1068 RVA: 0x0001A5C4 File Offset: 0x000187C4
			// (set) Token: 0x0600042D RID: 1069 RVA: 0x0001A5F8 File Offset: 0x000187F8
			public unsafe CodeHashGenerator field_Public_CodeHashGenerator_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodeHashGenerator._CalculationAwaiter_d__20.NativeFieldInfoPtr_field_Public_CodeHashGenerator_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CodeHashGenerator>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodeHashGenerator._CalculationAwaiter_d__20.NativeFieldInfoPtr_field_Public_CodeHashGenerator_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400048A RID: 1162
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x0400048B RID: 1163
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

			// Token: 0x0400048C RID: 1164
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_CodeHashGenerator_0;

			// Token: 0x0400048D RID: 1165
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x0400048E RID: 1166
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400048F RID: 1167
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04000490 RID: 1168
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x04000491 RID: 1169
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000492 RID: 1170
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}
	}
}
