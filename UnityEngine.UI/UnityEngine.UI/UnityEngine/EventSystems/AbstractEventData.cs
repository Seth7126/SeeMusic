using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.EventSystems
{
	// Token: 0x0200009A RID: 154
	public class AbstractEventData : Object
	{
		// Token: 0x06000AC7 RID: 2759 RVA: 0x00037C74 File Offset: 0x00035E74
		[CallerCount(0)]
		public unsafe virtual void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AbstractEventData.NativeMethodInfoPtr_Reset_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AC8 RID: 2760 RVA: 0x00037CC4 File Offset: 0x00035EC4
		[CallerCount(0)]
		public unsafe virtual void Use()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AbstractEventData.NativeMethodInfoPtr_Use_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000386 RID: 902
		// (get) Token: 0x06000AC9 RID: 2761 RVA: 0x00037D14 File Offset: 0x00035F14
		public unsafe virtual bool used
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 52551, RefRangeEnd = 52559, XrefRangeStart = 52551, XrefRangeEnd = 52559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AbstractEventData.NativeMethodInfoPtr_get_used_Public_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000ACA RID: 2762 RVA: 0x00037D70 File Offset: 0x00035F70
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AbstractEventData()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AbstractEventData>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AbstractEventData.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000ACB RID: 2763 RVA: 0x00037DBC File Offset: 0x00035FBC
		// Note: this type is marked as 'beforefieldinit'.
		static AbstractEventData()
		{
			Il2CppClassPointerStore<AbstractEventData>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UI.dll", "UnityEngine.EventSystems", "AbstractEventData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AbstractEventData>.NativeClassPtr);
			AbstractEventData.NativeFieldInfoPtr_m_Used = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AbstractEventData>.NativeClassPtr, "m_Used");
			AbstractEventData.NativeMethodInfoPtr_Reset_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbstractEventData>.NativeClassPtr, 100664800);
			AbstractEventData.NativeMethodInfoPtr_Use_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbstractEventData>.NativeClassPtr, 100664801);
			AbstractEventData.NativeMethodInfoPtr_get_used_Public_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbstractEventData>.NativeClassPtr, 100664802);
			AbstractEventData.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbstractEventData>.NativeClassPtr, 100664803);
		}

		// Token: 0x06000ACC RID: 2764 RVA: 0x000025B8 File Offset: 0x000007B8
		public AbstractEventData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x06000ACD RID: 2765 RVA: 0x00037E50 File Offset: 0x00036050
		// (set) Token: 0x06000ACE RID: 2766 RVA: 0x00037E78 File Offset: 0x00036078
		public unsafe bool m_Used
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbstractEventData.NativeFieldInfoPtr_m_Used);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbstractEventData.NativeFieldInfoPtr_m_Used)) = value;
			}
		}

		// Token: 0x0400087F RID: 2175
		private static readonly IntPtr NativeFieldInfoPtr_m_Used;

		// Token: 0x04000880 RID: 2176
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Virtual_New_Void_0;

		// Token: 0x04000881 RID: 2177
		private static readonly IntPtr NativeMethodInfoPtr_Use_Public_Virtual_New_Void_0;

		// Token: 0x04000882 RID: 2178
		private static readonly IntPtr NativeMethodInfoPtr_get_used_Public_Virtual_New_get_Boolean_0;

		// Token: 0x04000883 RID: 2179
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
