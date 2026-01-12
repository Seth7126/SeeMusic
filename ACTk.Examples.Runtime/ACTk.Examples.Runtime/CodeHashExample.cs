using System;
using CodeStage.AntiCheat.Genuine.CodeHash;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace CodeStage.AntiCheat.Examples
{
	// Token: 0x02000009 RID: 9
	public class CodeHashExample : MonoBehaviour
	{
		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000081 RID: 129 RVA: 0x00003CDC File Offset: 0x00001EDC
		// (set) Token: 0x06000082 RID: 130 RVA: 0x00003D34 File Offset: 0x00001F34
		public unsafe HashGeneratorResult LastResult
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodeHashExample.NativeMethodInfoPtr_get_LastResult_Public_get_HashGeneratorResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodeHashExample.NativeMethodInfoPtr_set_LastResult_Private_set_Void_HashGeneratorResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000083 RID: 131 RVA: 0x00003D90 File Offset: 0x00001F90
		public unsafe bool IsBusy
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1157279, XrefRangeEnd = 1157285, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodeHashExample.NativeMethodInfoPtr_get_IsBusy_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000084 RID: 132 RVA: 0x00003DE0 File Offset: 0x00001FE0
		public unsafe bool IsSupported
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1157285, XrefRangeEnd = 1157286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodeHashExample.NativeMethodInfoPtr_get_IsSupported_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000085 RID: 133 RVA: 0x00003E30 File Offset: 0x00002030
		public unsafe bool IsGenuineValueSetInInspector
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1157286, XrefRangeEnd = 1157287, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodeHashExample.NativeMethodInfoPtr_get_IsGenuineValueSetInInspector_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00003E80 File Offset: 0x00002080
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1157287, XrefRangeEnd = 1157288, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodeHashExample.NativeMethodInfoPtr_Init_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00003EC4 File Offset: 0x000020C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1157288, XrefRangeEnd = 1157301, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StartGeneration()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodeHashExample.NativeMethodInfoPtr_StartGeneration_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000088 RID: 136 RVA: 0x00003F08 File Offset: 0x00002108
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1157301, XrefRangeEnd = 1157303, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool SummaryHashMatches()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodeHashExample.NativeMethodInfoPtr_SummaryHashMatches_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00003F58 File Offset: 0x00002158
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1157303, XrefRangeEnd = 1157319, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnHashGenerated(HashGeneratorResult result)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodeHashExample.NativeMethodInfoPtr_OnHashGenerated_Private_Void_HashGeneratorResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00003FB4 File Offset: 0x000021B4
		[CallerCount(28)]
		[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CodeHashExample()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CodeHashExample>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodeHashExample.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00004000 File Offset: 0x00002200
		// Note: this type is marked as 'beforefieldinit'.
		static CodeHashExample()
		{
			Il2CppClassPointerStore<CodeHashExample>.NativeClassPtr = IL2CPP.GetIl2CppClass("ACTk.Examples.Runtime.dll", "CodeStage.AntiCheat.Examples", "CodeHashExample");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CodeHashExample>.NativeClassPtr);
			CodeHashExample.NativeFieldInfoPtr_savedSummaryHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodeHashExample>.NativeClassPtr, "savedSummaryHash");
			CodeHashExample.NativeFieldInfoPtr_field_Private_HashGeneratorResult_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodeHashExample>.NativeClassPtr, "<LastResult>k__BackingField");
			CodeHashExample.NativeMethodInfoPtr_get_LastResult_Public_get_HashGeneratorResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodeHashExample>.NativeClassPtr, 100663330);
			CodeHashExample.NativeMethodInfoPtr_set_LastResult_Private_set_Void_HashGeneratorResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodeHashExample>.NativeClassPtr, 100663331);
			CodeHashExample.NativeMethodInfoPtr_get_IsBusy_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodeHashExample>.NativeClassPtr, 100663332);
			CodeHashExample.NativeMethodInfoPtr_get_IsSupported_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodeHashExample>.NativeClassPtr, 100663333);
			CodeHashExample.NativeMethodInfoPtr_get_IsGenuineValueSetInInspector_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodeHashExample>.NativeClassPtr, 100663334);
			CodeHashExample.NativeMethodInfoPtr_Init_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodeHashExample>.NativeClassPtr, 100663335);
			CodeHashExample.NativeMethodInfoPtr_StartGeneration_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodeHashExample>.NativeClassPtr, 100663336);
			CodeHashExample.NativeMethodInfoPtr_SummaryHashMatches_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodeHashExample>.NativeClassPtr, 100663337);
			CodeHashExample.NativeMethodInfoPtr_OnHashGenerated_Private_Void_HashGeneratorResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodeHashExample>.NativeClassPtr, 100663338);
			CodeHashExample.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodeHashExample>.NativeClassPtr, 100663339);
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00002448 File Offset: 0x00000648
		public CodeHashExample(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600008D RID: 141 RVA: 0x00004120 File Offset: 0x00002320
		// (set) Token: 0x0600008E RID: 142 RVA: 0x00004149 File Offset: 0x00002349
		public unsafe string savedSummaryHash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodeHashExample.NativeFieldInfoPtr_savedSummaryHash);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodeHashExample.NativeFieldInfoPtr_savedSummaryHash), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600008F RID: 143 RVA: 0x00004170 File Offset: 0x00002370
		// (set) Token: 0x06000090 RID: 144 RVA: 0x000041A4 File Offset: 0x000023A4
		public unsafe HashGeneratorResult field_Private_HashGeneratorResult_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodeHashExample.NativeFieldInfoPtr_field_Private_HashGeneratorResult_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashGeneratorResult>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodeHashExample.NativeFieldInfoPtr_field_Private_HashGeneratorResult_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000050 RID: 80
		private static readonly IntPtr NativeFieldInfoPtr_savedSummaryHash;

		// Token: 0x04000051 RID: 81
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_HashGeneratorResult_0;

		// Token: 0x04000052 RID: 82
		private static readonly IntPtr NativeMethodInfoPtr_get_LastResult_Public_get_HashGeneratorResult_0;

		// Token: 0x04000053 RID: 83
		private static readonly IntPtr NativeMethodInfoPtr_set_LastResult_Private_set_Void_HashGeneratorResult_0;

		// Token: 0x04000054 RID: 84
		private static readonly IntPtr NativeMethodInfoPtr_get_IsBusy_Public_get_Boolean_0;

		// Token: 0x04000055 RID: 85
		private static readonly IntPtr NativeMethodInfoPtr_get_IsSupported_Public_get_Boolean_0;

		// Token: 0x04000056 RID: 86
		private static readonly IntPtr NativeMethodInfoPtr_get_IsGenuineValueSetInInspector_Public_get_Boolean_0;

		// Token: 0x04000057 RID: 87
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_0;

		// Token: 0x04000058 RID: 88
		private static readonly IntPtr NativeMethodInfoPtr_StartGeneration_Public_Void_0;

		// Token: 0x04000059 RID: 89
		private static readonly IntPtr NativeMethodInfoPtr_SummaryHashMatches_Public_Boolean_0;

		// Token: 0x0400005A RID: 90
		private static readonly IntPtr NativeMethodInfoPtr_OnHashGenerated_Private_Void_HashGeneratorResult_0;

		// Token: 0x0400005B RID: 91
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
