using System;
using AudioSynthesis.Bank.Patches;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace AudioSynthesis.Bank
{
	// Token: 0x0200003B RID: 59
	public class PatchAsset : Object
	{
		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x06000266 RID: 614 RVA: 0x0000BBF8 File Offset: 0x00009DF8
		public unsafe string Name
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PatchAsset.NativeMethodInfoPtr_get_Name_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x06000267 RID: 615 RVA: 0x0000BC44 File Offset: 0x00009E44
		public unsafe Patch Patch
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PatchAsset.NativeMethodInfoPtr_get_Patch_Public_get_Patch_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Patch>(intPtr3) : null;
			}
		}

		// Token: 0x06000268 RID: 616 RVA: 0x0000BC9C File Offset: 0x00009E9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1125417, XrefRangeEnd = 1125427, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PatchAsset(string name, Patch patch)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PatchAsset>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(patch);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PatchAsset.NativeMethodInfoPtr__ctor_Public_Void_String_Patch_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000269 RID: 617 RVA: 0x0000BD18 File Offset: 0x00009F18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1125427, XrefRangeEnd = 1125429, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PatchAsset.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600026A RID: 618 RVA: 0x0000BD70 File Offset: 0x00009F70
		// Note: this type is marked as 'beforefieldinit'.
		static PatchAsset()
		{
			Il2CppClassPointerStore<PatchAsset>.NativeClassPtr = IL2CPP.GetIl2CppClass("csharpsynth.dll", "AudioSynthesis.Bank", "PatchAsset");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PatchAsset>.NativeClassPtr);
			PatchAsset.NativeFieldInfoPtr_assetName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PatchAsset>.NativeClassPtr, "assetName");
			PatchAsset.NativeFieldInfoPtr_patch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PatchAsset>.NativeClassPtr, "patch");
			PatchAsset.NativeMethodInfoPtr_get_Name_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PatchAsset>.NativeClassPtr, 100663482);
			PatchAsset.NativeMethodInfoPtr_get_Patch_Public_get_Patch_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PatchAsset>.NativeClassPtr, 100663483);
			PatchAsset.NativeMethodInfoPtr__ctor_Public_Void_String_Patch_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PatchAsset>.NativeClassPtr, 100663484);
			PatchAsset.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PatchAsset>.NativeClassPtr, 100663485);
		}

		// Token: 0x0600026B RID: 619 RVA: 0x0000245C File Offset: 0x0000065C
		public PatchAsset(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x0600026C RID: 620 RVA: 0x0000BE18 File Offset: 0x0000A018
		// (set) Token: 0x0600026D RID: 621 RVA: 0x0000BE41 File Offset: 0x0000A041
		public unsafe string assetName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PatchAsset.NativeFieldInfoPtr_assetName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PatchAsset.NativeFieldInfoPtr_assetName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x0600026E RID: 622 RVA: 0x0000BE68 File Offset: 0x0000A068
		// (set) Token: 0x0600026F RID: 623 RVA: 0x0000BE9C File Offset: 0x0000A09C
		public unsafe Patch patch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PatchAsset.NativeFieldInfoPtr_patch);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Patch>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PatchAsset.NativeFieldInfoPtr_patch), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000236 RID: 566
		private static readonly IntPtr NativeFieldInfoPtr_assetName;

		// Token: 0x04000237 RID: 567
		private static readonly IntPtr NativeFieldInfoPtr_patch;

		// Token: 0x04000238 RID: 568
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Public_get_String_0;

		// Token: 0x04000239 RID: 569
		private static readonly IntPtr NativeMethodInfoPtr_get_Patch_Public_get_Patch_0;

		// Token: 0x0400023A RID: 570
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Patch_0;

		// Token: 0x0400023B RID: 571
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
