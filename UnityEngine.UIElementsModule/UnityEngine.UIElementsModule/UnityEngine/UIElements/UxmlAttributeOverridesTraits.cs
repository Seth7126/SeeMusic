using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x020002C4 RID: 708
	public class UxmlAttributeOverridesTraits : UxmlTraits
	{
		// Token: 0x060025EE RID: 9710 RVA: 0x000B34C4 File Offset: 0x000B16C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 663018, XrefRangeEnd = 663027, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UxmlAttributeOverridesTraits()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UxmlAttributeOverridesTraits>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UxmlAttributeOverridesTraits.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025EF RID: 9711 RVA: 0x000B3510 File Offset: 0x000B1710
		// Note: this type is marked as 'beforefieldinit'.
		static UxmlAttributeOverridesTraits()
		{
			Il2CppClassPointerStore<UxmlAttributeOverridesTraits>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "UxmlAttributeOverridesTraits");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UxmlAttributeOverridesTraits>.NativeClassPtr);
			UxmlAttributeOverridesTraits.NativeFieldInfoPtr_m_ElementName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UxmlAttributeOverridesTraits>.NativeClassPtr, "m_ElementName");
			UxmlAttributeOverridesTraits.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlAttributeOverridesTraits>.NativeClassPtr, 100667760);
		}

		// Token: 0x060025F0 RID: 9712 RVA: 0x000256A3 File Offset: 0x000238A3
		public UxmlAttributeOverridesTraits(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000BC4 RID: 3012
		// (get) Token: 0x060025F1 RID: 9713 RVA: 0x000B3568 File Offset: 0x000B1768
		// (set) Token: 0x060025F2 RID: 9714 RVA: 0x000B359C File Offset: 0x000B179C
		public unsafe UxmlStringAttributeDescription m_ElementName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UxmlAttributeOverridesTraits.NativeFieldInfoPtr_m_ElementName);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlStringAttributeDescription>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UxmlAttributeOverridesTraits.NativeFieldInfoPtr_m_ElementName), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BC5 RID: 3013
		// (get) Token: 0x060025F3 RID: 9715 RVA: 0x00003789 File Offset: 0x00001989
		public override IEnumerable<UxmlChildElementDescription> uxmlChildElementsDescription
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x04001AAA RID: 6826
		private static readonly IntPtr NativeFieldInfoPtr_m_ElementName;

		// Token: 0x04001AAB RID: 6827
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020002C5 RID: 709
		public sealed class <get_uxmlChildElementsDescription>d__3
		{
		}
	}
}
