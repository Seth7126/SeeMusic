using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.VFX.Utility
{
	// Token: 0x0200003A RID: 58
	public class VFXBinderAttribute : PropertyAttribute
	{
		// Token: 0x060003F3 RID: 1011 RVA: 0x000124B8 File Offset: 0x000106B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VFXBinderAttribute(string menuPath)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VFXBinderAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(menuPath);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXBinderAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x0001251C File Offset: 0x0001071C
		// Note: this type is marked as 'beforefieldinit'.
		static VFXBinderAttribute()
		{
			Il2CppClassPointerStore<VFXBinderAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.VisualEffectGraph.Runtime.dll", "UnityEngine.VFX.Utility", "VFXBinderAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VFXBinderAttribute>.NativeClassPtr);
			VFXBinderAttribute.NativeFieldInfoPtr_MenuPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXBinderAttribute>.NativeClassPtr, "MenuPath");
			VFXBinderAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXBinderAttribute>.NativeClassPtr, 100663619);
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x00012574 File Offset: 0x00010774
		public VFXBinderAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x060003F6 RID: 1014 RVA: 0x00012580 File Offset: 0x00010780
		// (set) Token: 0x060003F7 RID: 1015 RVA: 0x000125A9 File Offset: 0x000107A9
		public unsafe string MenuPath
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXBinderAttribute.NativeFieldInfoPtr_MenuPath);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXBinderAttribute.NativeFieldInfoPtr_MenuPath), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000293 RID: 659
		private static readonly IntPtr NativeFieldInfoPtr_MenuPath;

		// Token: 0x04000294 RID: 660
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;
	}
}
