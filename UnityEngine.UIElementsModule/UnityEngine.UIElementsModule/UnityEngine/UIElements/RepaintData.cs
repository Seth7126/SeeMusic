using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x02000055 RID: 85
	public class RepaintData : Object
	{
		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x06000351 RID: 849 RVA: 0x00010EE8 File Offset: 0x0000F0E8
		// (set) Token: 0x06000360 RID: 864 RVA: 0x00003789 File Offset: 0x00001989
		public unsafe Matrix4x4 currentOffset
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RepaintData.NativeMethodInfoPtr_get_currentOffset_Public_get_Matrix4x4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x06000352 RID: 850 RVA: 0x00010F38 File Offset: 0x0000F138
		// (set) Token: 0x06000363 RID: 867 RVA: 0x00003789 File Offset: 0x00001989
		public unsafe Rect currentWorldClip
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RepaintData.NativeMethodInfoPtr_get_currentWorldClip_Public_get_Rect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06000353 RID: 851 RVA: 0x00010F88 File Offset: 0x0000F188
		// (set) Token: 0x06000354 RID: 852 RVA: 0x00010FE0 File Offset: 0x0000F1E0
		public unsafe Event repaintEvent
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RepaintData.NativeMethodInfoPtr_get_repaintEvent_Public_get_Event_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Event>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RepaintData.NativeMethodInfoPtr_set_repaintEvent_Public_set_Void_Event_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000355 RID: 853 RVA: 0x0001103C File Offset: 0x0000F23C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 623818, XrefRangeEnd = 623821, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RepaintData()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RepaintData>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RepaintData.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000356 RID: 854 RVA: 0x00011088 File Offset: 0x0000F288
		// Note: this type is marked as 'beforefieldinit'.
		static RepaintData()
		{
			Il2CppClassPointerStore<RepaintData>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "RepaintData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RepaintData>.NativeClassPtr);
			RepaintData.NativeFieldInfoPtr_field_Private_Matrix4x4_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RepaintData>.NativeClassPtr, "<currentOffset>k__BackingField");
			RepaintData.NativeFieldInfoPtr_field_Private_Vector2_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RepaintData>.NativeClassPtr, "<mousePosition>k__BackingField");
			RepaintData.NativeFieldInfoPtr_field_Private_Rect_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RepaintData>.NativeClassPtr, "<currentWorldClip>k__BackingField");
			RepaintData.NativeFieldInfoPtr_field_Private_Event_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RepaintData>.NativeClassPtr, "<repaintEvent>k__BackingField");
			RepaintData.NativeMethodInfoPtr_get_currentOffset_Public_get_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RepaintData>.NativeClassPtr, 100663660);
			RepaintData.NativeMethodInfoPtr_get_currentWorldClip_Public_get_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RepaintData>.NativeClassPtr, 100663661);
			RepaintData.NativeMethodInfoPtr_get_repaintEvent_Public_get_Event_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RepaintData>.NativeClassPtr, 100663662);
			RepaintData.NativeMethodInfoPtr_set_repaintEvent_Public_set_Void_Event_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RepaintData>.NativeClassPtr, 100663663);
			RepaintData.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RepaintData>.NativeClassPtr, 100663664);
		}

		// Token: 0x06000357 RID: 855 RVA: 0x000022B4 File Offset: 0x000004B4
		public RepaintData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x06000358 RID: 856 RVA: 0x0001116C File Offset: 0x0000F36C
		// (set) Token: 0x06000359 RID: 857 RVA: 0x00011194 File Offset: 0x0000F394
		public unsafe Matrix4x4 field_Private_Matrix4x4_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RepaintData.NativeFieldInfoPtr_field_Private_Matrix4x4_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RepaintData.NativeFieldInfoPtr_field_Private_Matrix4x4_0)) = value;
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x0600035A RID: 858 RVA: 0x000111B8 File Offset: 0x0000F3B8
		// (set) Token: 0x0600035B RID: 859 RVA: 0x000111E0 File Offset: 0x0000F3E0
		public unsafe Vector2 field_Private_Vector2_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RepaintData.NativeFieldInfoPtr_field_Private_Vector2_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RepaintData.NativeFieldInfoPtr_field_Private_Vector2_0)) = value;
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x0600035C RID: 860 RVA: 0x00011204 File Offset: 0x0000F404
		// (set) Token: 0x0600035D RID: 861 RVA: 0x0001122C File Offset: 0x0000F42C
		public unsafe Rect field_Private_Rect_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RepaintData.NativeFieldInfoPtr_field_Private_Rect_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RepaintData.NativeFieldInfoPtr_field_Private_Rect_0)) = value;
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x0600035E RID: 862 RVA: 0x00011250 File Offset: 0x0000F450
		// (set) Token: 0x0600035F RID: 863 RVA: 0x00011284 File Offset: 0x0000F484
		public unsafe Event field_Private_Event_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RepaintData.NativeFieldInfoPtr_field_Private_Event_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Event>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RepaintData.NativeFieldInfoPtr_field_Private_Event_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000361 RID: 865 RVA: 0x00003789 File Offset: 0x00001989
		// (set) Token: 0x06000362 RID: 866 RVA: 0x00003789 File Offset: 0x00001989
		public Vector2 mousePosition
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x0400026D RID: 621
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Matrix4x4_0;

		// Token: 0x0400026E RID: 622
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Vector2_0;

		// Token: 0x0400026F RID: 623
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Rect_0;

		// Token: 0x04000270 RID: 624
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Event_0;

		// Token: 0x04000271 RID: 625
		private static readonly IntPtr NativeMethodInfoPtr_get_currentOffset_Public_get_Matrix4x4_0;

		// Token: 0x04000272 RID: 626
		private static readonly IntPtr NativeMethodInfoPtr_get_currentWorldClip_Public_get_Rect_0;

		// Token: 0x04000273 RID: 627
		private static readonly IntPtr NativeMethodInfoPtr_get_repaintEvent_Public_get_Event_0;

		// Token: 0x04000274 RID: 628
		private static readonly IntPtr NativeMethodInfoPtr_set_repaintEvent_Public_set_Void_Event_0;

		// Token: 0x04000275 RID: 629
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
