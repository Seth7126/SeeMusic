using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x020002BE RID: 702
	public class UxmlStyleTraits : UxmlTraits
	{
		// Token: 0x060025C8 RID: 9672 RVA: 0x000B2CC4 File Offset: 0x000B0EC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 662956, XrefRangeEnd = 662979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UxmlStyleTraits()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UxmlStyleTraits>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UxmlStyleTraits.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025C9 RID: 9673 RVA: 0x000B2D10 File Offset: 0x000B0F10
		// Note: this type is marked as 'beforefieldinit'.
		static UxmlStyleTraits()
		{
			Il2CppClassPointerStore<UxmlStyleTraits>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "UxmlStyleTraits");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UxmlStyleTraits>.NativeClassPtr);
			UxmlStyleTraits.NativeFieldInfoPtr_m_Name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UxmlStyleTraits>.NativeClassPtr, "m_Name");
			UxmlStyleTraits.NativeFieldInfoPtr_m_Path = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UxmlStyleTraits>.NativeClassPtr, "m_Path");
			UxmlStyleTraits.NativeFieldInfoPtr_m_Src = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UxmlStyleTraits>.NativeClassPtr, "m_Src");
			UxmlStyleTraits.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlStyleTraits>.NativeClassPtr, 100667750);
		}

		// Token: 0x060025CA RID: 9674 RVA: 0x000256A3 File Offset: 0x000238A3
		public UxmlStyleTraits(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000BB2 RID: 2994
		// (get) Token: 0x060025CB RID: 9675 RVA: 0x000B2D90 File Offset: 0x000B0F90
		// (set) Token: 0x060025CC RID: 9676 RVA: 0x000B2DC4 File Offset: 0x000B0FC4
		public unsafe UxmlStringAttributeDescription m_Name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UxmlStyleTraits.NativeFieldInfoPtr_m_Name);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlStringAttributeDescription>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UxmlStyleTraits.NativeFieldInfoPtr_m_Name), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BB3 RID: 2995
		// (get) Token: 0x060025CD RID: 9677 RVA: 0x000B2DEC File Offset: 0x000B0FEC
		// (set) Token: 0x060025CE RID: 9678 RVA: 0x000B2E20 File Offset: 0x000B1020
		public unsafe UxmlStringAttributeDescription m_Path
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UxmlStyleTraits.NativeFieldInfoPtr_m_Path);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlStringAttributeDescription>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UxmlStyleTraits.NativeFieldInfoPtr_m_Path), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BB4 RID: 2996
		// (get) Token: 0x060025CF RID: 9679 RVA: 0x000B2E48 File Offset: 0x000B1048
		// (set) Token: 0x060025D0 RID: 9680 RVA: 0x000B2E7C File Offset: 0x000B107C
		public unsafe UxmlStringAttributeDescription m_Src
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UxmlStyleTraits.NativeFieldInfoPtr_m_Src);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlStringAttributeDescription>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UxmlStyleTraits.NativeFieldInfoPtr_m_Src), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BB5 RID: 2997
		// (get) Token: 0x060025D1 RID: 9681 RVA: 0x00003789 File Offset: 0x00001989
		public override IEnumerable<UxmlChildElementDescription> uxmlChildElementsDescription
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x04001A9A RID: 6810
		private static readonly IntPtr NativeFieldInfoPtr_m_Name;

		// Token: 0x04001A9B RID: 6811
		private static readonly IntPtr NativeFieldInfoPtr_m_Path;

		// Token: 0x04001A9C RID: 6812
		private static readonly IntPtr NativeFieldInfoPtr_m_Src;

		// Token: 0x04001A9D RID: 6813
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020002BF RID: 703
		public sealed class <get_uxmlChildElementsDescription>d__4
		{
		}
	}
}
