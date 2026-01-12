using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x020002BB RID: 699
	public class UxmlRootElementTraits : UxmlTraits
	{
		// Token: 0x060025B7 RID: 9655 RVA: 0x000B28F8 File Offset: 0x000B0AF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 662932, XrefRangeEnd = 662948, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UxmlRootElementTraits()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UxmlRootElementTraits>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UxmlRootElementTraits.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025B8 RID: 9656 RVA: 0x000B2944 File Offset: 0x000B0B44
		// Note: this type is marked as 'beforefieldinit'.
		static UxmlRootElementTraits()
		{
			Il2CppClassPointerStore<UxmlRootElementTraits>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "UxmlRootElementTraits");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UxmlRootElementTraits>.NativeClassPtr);
			UxmlRootElementTraits.NativeFieldInfoPtr_m_Name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UxmlRootElementTraits>.NativeClassPtr, "m_Name");
			UxmlRootElementTraits.NativeFieldInfoPtr_m_Class = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UxmlRootElementTraits>.NativeClassPtr, "m_Class");
			UxmlRootElementTraits.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlRootElementTraits>.NativeClassPtr, 100667745);
		}

		// Token: 0x060025B9 RID: 9657 RVA: 0x000256A3 File Offset: 0x000238A3
		public UxmlRootElementTraits(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000BAA RID: 2986
		// (get) Token: 0x060025BA RID: 9658 RVA: 0x000B29B0 File Offset: 0x000B0BB0
		// (set) Token: 0x060025BB RID: 9659 RVA: 0x000B29E4 File Offset: 0x000B0BE4
		public unsafe UxmlStringAttributeDescription m_Name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UxmlRootElementTraits.NativeFieldInfoPtr_m_Name);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlStringAttributeDescription>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UxmlRootElementTraits.NativeFieldInfoPtr_m_Name), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BAB RID: 2987
		// (get) Token: 0x060025BC RID: 9660 RVA: 0x000B2A0C File Offset: 0x000B0C0C
		// (set) Token: 0x060025BD RID: 9661 RVA: 0x000B2A40 File Offset: 0x000B0C40
		public unsafe UxmlStringAttributeDescription m_Class
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UxmlRootElementTraits.NativeFieldInfoPtr_m_Class);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlStringAttributeDescription>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UxmlRootElementTraits.NativeFieldInfoPtr_m_Class), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BAC RID: 2988
		// (get) Token: 0x060025BE RID: 9662 RVA: 0x00003789 File Offset: 0x00001989
		public override IEnumerable<UxmlChildElementDescription> uxmlChildElementsDescription
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x04001A93 RID: 6803
		private static readonly IntPtr NativeFieldInfoPtr_m_Name;

		// Token: 0x04001A94 RID: 6804
		private static readonly IntPtr NativeFieldInfoPtr_m_Class;

		// Token: 0x04001A95 RID: 6805
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020002BC RID: 700
		public sealed class <get_uxmlChildElementsDescription>d__3
		{
		}
	}
}
