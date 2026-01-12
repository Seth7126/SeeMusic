using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x020002C1 RID: 705
	public class UxmlTemplateTraits : UxmlTraits
	{
		// Token: 0x060025DB RID: 9691 RVA: 0x000B30C4 File Offset: 0x000B12C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 662987, XrefRangeEnd = 663010, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UxmlTemplateTraits()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UxmlTemplateTraits>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UxmlTemplateTraits.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025DC RID: 9692 RVA: 0x000B3110 File Offset: 0x000B1310
		// Note: this type is marked as 'beforefieldinit'.
		static UxmlTemplateTraits()
		{
			Il2CppClassPointerStore<UxmlTemplateTraits>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "UxmlTemplateTraits");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UxmlTemplateTraits>.NativeClassPtr);
			UxmlTemplateTraits.NativeFieldInfoPtr_m_Name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UxmlTemplateTraits>.NativeClassPtr, "m_Name");
			UxmlTemplateTraits.NativeFieldInfoPtr_m_Path = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UxmlTemplateTraits>.NativeClassPtr, "m_Path");
			UxmlTemplateTraits.NativeFieldInfoPtr_m_Src = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UxmlTemplateTraits>.NativeClassPtr, "m_Src");
			UxmlTemplateTraits.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlTemplateTraits>.NativeClassPtr, 100667755);
		}

		// Token: 0x060025DD RID: 9693 RVA: 0x000256A3 File Offset: 0x000238A3
		public UxmlTemplateTraits(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000BBB RID: 3003
		// (get) Token: 0x060025DE RID: 9694 RVA: 0x000B3190 File Offset: 0x000B1390
		// (set) Token: 0x060025DF RID: 9695 RVA: 0x000B31C4 File Offset: 0x000B13C4
		public unsafe UxmlStringAttributeDescription m_Name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UxmlTemplateTraits.NativeFieldInfoPtr_m_Name);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlStringAttributeDescription>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UxmlTemplateTraits.NativeFieldInfoPtr_m_Name), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BBC RID: 3004
		// (get) Token: 0x060025E0 RID: 9696 RVA: 0x000B31EC File Offset: 0x000B13EC
		// (set) Token: 0x060025E1 RID: 9697 RVA: 0x000B3220 File Offset: 0x000B1420
		public unsafe UxmlStringAttributeDescription m_Path
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UxmlTemplateTraits.NativeFieldInfoPtr_m_Path);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlStringAttributeDescription>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UxmlTemplateTraits.NativeFieldInfoPtr_m_Path), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BBD RID: 3005
		// (get) Token: 0x060025E2 RID: 9698 RVA: 0x000B3248 File Offset: 0x000B1448
		// (set) Token: 0x060025E3 RID: 9699 RVA: 0x000B327C File Offset: 0x000B147C
		public unsafe UxmlStringAttributeDescription m_Src
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UxmlTemplateTraits.NativeFieldInfoPtr_m_Src);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlStringAttributeDescription>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UxmlTemplateTraits.NativeFieldInfoPtr_m_Src), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BBE RID: 3006
		// (get) Token: 0x060025E4 RID: 9700 RVA: 0x00003789 File Offset: 0x00001989
		public override IEnumerable<UxmlChildElementDescription> uxmlChildElementsDescription
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x04001AA2 RID: 6818
		private static readonly IntPtr NativeFieldInfoPtr_m_Name;

		// Token: 0x04001AA3 RID: 6819
		private static readonly IntPtr NativeFieldInfoPtr_m_Path;

		// Token: 0x04001AA4 RID: 6820
		private static readonly IntPtr NativeFieldInfoPtr_m_Src;

		// Token: 0x04001AA5 RID: 6821
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020002C2 RID: 706
		public sealed class <get_uxmlChildElementsDescription>d__4
		{
		}
	}
}
