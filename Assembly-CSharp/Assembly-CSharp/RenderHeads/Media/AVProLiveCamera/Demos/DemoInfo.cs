using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

namespace RenderHeads.Media.AVProLiveCamera.Demos
{
	// Token: 0x020002EB RID: 747
	public class DemoInfo : MonoBehaviour
	{
		// Token: 0x06008577 RID: 34167 RVA: 0x002C63A0 File Offset: 0x002C45A0
		[CallerCount(28)]
		[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DemoInfo()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DemoInfo>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DemoInfo.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008578 RID: 34168 RVA: 0x002C63EC File Offset: 0x002C45EC
		// Note: this type is marked as 'beforefieldinit'.
		static DemoInfo()
		{
			Il2CppClassPointerStore<DemoInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "RenderHeads.Media.AVProLiveCamera.Demos", "DemoInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DemoInfo>.NativeClassPtr);
			DemoInfo.NativeFieldInfoPtr__title = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DemoInfo>.NativeClassPtr, "_title");
			DemoInfo.NativeFieldInfoPtr__description = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DemoInfo>.NativeClassPtr, "_description");
			DemoInfo.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DemoInfo>.NativeClassPtr, 100684490);
		}

		// Token: 0x06008579 RID: 34169 RVA: 0x000057FC File Offset: 0x000039FC
		public DemoInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170019F8 RID: 6648
		// (get) Token: 0x0600857A RID: 34170 RVA: 0x002C6458 File Offset: 0x002C4658
		// (set) Token: 0x0600857B RID: 34171 RVA: 0x002C6481 File Offset: 0x002C4681
		public unsafe string _title
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DemoInfo.NativeFieldInfoPtr__title);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DemoInfo.NativeFieldInfoPtr__title), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170019F9 RID: 6649
		// (get) Token: 0x0600857C RID: 34172 RVA: 0x002C64A8 File Offset: 0x002C46A8
		// (set) Token: 0x0600857D RID: 34173 RVA: 0x002C64D1 File Offset: 0x002C46D1
		public unsafe string _description
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DemoInfo.NativeFieldInfoPtr__description);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DemoInfo.NativeFieldInfoPtr__description), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04006C6A RID: 27754
		private static readonly IntPtr NativeFieldInfoPtr__title;

		// Token: 0x04006C6B RID: 27755
		private static readonly IntPtr NativeFieldInfoPtr__description;

		// Token: 0x04006C6C RID: 27756
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
