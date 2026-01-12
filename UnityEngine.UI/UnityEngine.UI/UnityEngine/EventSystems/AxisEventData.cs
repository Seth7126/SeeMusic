using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.EventSystems
{
	// Token: 0x02000099 RID: 153
	public class AxisEventData : BaseEventData
	{
		// Token: 0x17000383 RID: 899
		// (get) Token: 0x06000ABC RID: 2748 RVA: 0x00037968 File Offset: 0x00035B68
		// (set) Token: 0x06000ABD RID: 2749 RVA: 0x000379B8 File Offset: 0x00035BB8
		public unsafe Vector2 moveVector
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AxisEventData.NativeMethodInfoPtr_get_moveVector_Public_get_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 172953, RefRangeEnd = 172954, XrefRangeStart = 172953, XrefRangeEnd = 172954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AxisEventData.NativeMethodInfoPtr_set_moveVector_Public_set_Void_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000384 RID: 900
		// (get) Token: 0x06000ABE RID: 2750 RVA: 0x00037A0C File Offset: 0x00035C0C
		// (set) Token: 0x06000ABF RID: 2751 RVA: 0x00037A5C File Offset: 0x00035C5C
		public unsafe MoveDirection moveDir
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AxisEventData.NativeMethodInfoPtr_get_moveDir_Public_get_MoveDirection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AxisEventData.NativeMethodInfoPtr_set_moveDir_Public_set_Void_MoveDirection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000AC0 RID: 2752 RVA: 0x00037AB0 File Offset: 0x00035CB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1005036, XrefRangeEnd = 1005040, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AxisEventData(EventSystem eventSystem)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AxisEventData>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventSystem);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AxisEventData.NativeMethodInfoPtr__ctor_Public_Void_EventSystem_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000AC1 RID: 2753 RVA: 0x00037B14 File Offset: 0x00035D14
		// Note: this type is marked as 'beforefieldinit'.
		static AxisEventData()
		{
			Il2CppClassPointerStore<AxisEventData>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UI.dll", "UnityEngine.EventSystems", "AxisEventData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AxisEventData>.NativeClassPtr);
			AxisEventData.NativeFieldInfoPtr_field_Private_Vector2_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AxisEventData>.NativeClassPtr, "<moveVector>k__BackingField");
			AxisEventData.NativeFieldInfoPtr_field_Private_MoveDirection_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AxisEventData>.NativeClassPtr, "<moveDir>k__BackingField");
			AxisEventData.NativeMethodInfoPtr_get_moveVector_Public_get_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AxisEventData>.NativeClassPtr, 100664795);
			AxisEventData.NativeMethodInfoPtr_set_moveVector_Public_set_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AxisEventData>.NativeClassPtr, 100664796);
			AxisEventData.NativeMethodInfoPtr_get_moveDir_Public_get_MoveDirection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AxisEventData>.NativeClassPtr, 100664797);
			AxisEventData.NativeMethodInfoPtr_set_moveDir_Public_set_Void_MoveDirection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AxisEventData>.NativeClassPtr, 100664798);
			AxisEventData.NativeMethodInfoPtr__ctor_Public_Void_EventSystem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AxisEventData>.NativeClassPtr, 100664799);
		}

		// Token: 0x06000AC2 RID: 2754 RVA: 0x00037BD0 File Offset: 0x00035DD0
		public AxisEventData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000381 RID: 897
		// (get) Token: 0x06000AC3 RID: 2755 RVA: 0x00037BDC File Offset: 0x00035DDC
		// (set) Token: 0x06000AC4 RID: 2756 RVA: 0x00037C04 File Offset: 0x00035E04
		public unsafe Vector2 field_Private_Vector2_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AxisEventData.NativeFieldInfoPtr_field_Private_Vector2_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AxisEventData.NativeFieldInfoPtr_field_Private_Vector2_0)) = value;
			}
		}

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x06000AC5 RID: 2757 RVA: 0x00037C28 File Offset: 0x00035E28
		// (set) Token: 0x06000AC6 RID: 2758 RVA: 0x00037C50 File Offset: 0x00035E50
		public unsafe MoveDirection field_Private_MoveDirection_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AxisEventData.NativeFieldInfoPtr_field_Private_MoveDirection_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AxisEventData.NativeFieldInfoPtr_field_Private_MoveDirection_0)) = value;
			}
		}

		// Token: 0x04000878 RID: 2168
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Vector2_0;

		// Token: 0x04000879 RID: 2169
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_MoveDirection_0;

		// Token: 0x0400087A RID: 2170
		private static readonly IntPtr NativeMethodInfoPtr_get_moveVector_Public_get_Vector2_0;

		// Token: 0x0400087B RID: 2171
		private static readonly IntPtr NativeMethodInfoPtr_set_moveVector_Public_set_Void_Vector2_0;

		// Token: 0x0400087C RID: 2172
		private static readonly IntPtr NativeMethodInfoPtr_get_moveDir_Public_get_MoveDirection_0;

		// Token: 0x0400087D RID: 2173
		private static readonly IntPtr NativeMethodInfoPtr_set_moveDir_Public_set_Void_MoveDirection_0;

		// Token: 0x0400087E RID: 2174
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_EventSystem_0;
	}
}
