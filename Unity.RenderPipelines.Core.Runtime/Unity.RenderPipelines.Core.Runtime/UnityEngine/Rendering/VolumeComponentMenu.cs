using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x02000162 RID: 354
	public class VolumeComponentMenu : Attribute
	{
		// Token: 0x06001166 RID: 4454 RVA: 0x00055460 File Offset: 0x00053660
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 492325, RefRangeEnd = 492345, XrefRangeStart = 492325, XrefRangeEnd = 492345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VolumeComponentMenu(string menu)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VolumeComponentMenu>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(menu);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeComponentMenu.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001167 RID: 4455 RVA: 0x000554C4 File Offset: 0x000536C4
		// Note: this type is marked as 'beforefieldinit'.
		static VolumeComponentMenu()
		{
			Il2CppClassPointerStore<VolumeComponentMenu>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "VolumeComponentMenu");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VolumeComponentMenu>.NativeClassPtr);
			VolumeComponentMenu.NativeFieldInfoPtr_menu = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VolumeComponentMenu>.NativeClassPtr, "menu");
			VolumeComponentMenu.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeComponentMenu>.NativeClassPtr, 100665167);
		}

		// Token: 0x06001168 RID: 4456 RVA: 0x000020D4 File Offset: 0x000002D4
		public VolumeComponentMenu(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170004EE RID: 1262
		// (get) Token: 0x06001169 RID: 4457 RVA: 0x0005551C File Offset: 0x0005371C
		// (set) Token: 0x0600116A RID: 4458 RVA: 0x00055545 File Offset: 0x00053745
		public unsafe string menu
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumeComponentMenu.NativeFieldInfoPtr_menu);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VolumeComponentMenu.NativeFieldInfoPtr_menu), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000CDF RID: 3295
		private static readonly IntPtr NativeFieldInfoPtr_menu;

		// Token: 0x04000CE0 RID: 3296
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;
	}
}
