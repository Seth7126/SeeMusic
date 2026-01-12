using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x0200020F RID: 527
	public class NavigationTabEvent : NavigationEventBase<NavigationTabEvent>
	{
		// Token: 0x1700081B RID: 2075
		// (get) Token: 0x06001B0F RID: 6927 RVA: 0x00003789 File Offset: 0x00001989
		// (set) Token: 0x06001B06 RID: 6918 RVA: 0x00080A10 File Offset: 0x0007EC10
		public unsafe NavigationTabEvent.Direction direction
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NavigationTabEvent.NativeMethodInfoPtr_set_direction_Private_set_Void_Direction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001B07 RID: 6919 RVA: 0x00080A64 File Offset: 0x0007EC64
		[CallerCount(0)]
		public unsafe static NavigationTabEvent.Direction DetermineMoveDirection(int moveValue)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref moveValue;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NavigationTabEvent.NativeMethodInfoPtr_DetermineMoveDirection_Internal_Static_Direction_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001B08 RID: 6920 RVA: 0x00080AB8 File Offset: 0x0007ECB8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 651090, RefRangeEnd = 651091, XrefRangeStart = 651083, XrefRangeEnd = 651090, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static NavigationTabEvent GetPooled(int moveValue)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref moveValue;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NavigationTabEvent.NativeMethodInfoPtr_GetPooled_Public_Static_NavigationTabEvent_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<NavigationTabEvent>(intPtr3) : null;
			}
		}

		// Token: 0x06001B09 RID: 6921 RVA: 0x00080B14 File Offset: 0x0007ED14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 651091, XrefRangeEnd = 651094, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NavigationTabEvent.NativeMethodInfoPtr_Init_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001B0A RID: 6922 RVA: 0x00080B64 File Offset: 0x0007ED64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 651094, XrefRangeEnd = 651097, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NavigationTabEvent()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NavigationTabEvent>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NavigationTabEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001B0B RID: 6923 RVA: 0x00080BB0 File Offset: 0x0007EDB0
		// Note: this type is marked as 'beforefieldinit'.
		static NavigationTabEvent()
		{
			Il2CppClassPointerStore<NavigationTabEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "NavigationTabEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NavigationTabEvent>.NativeClassPtr);
			NavigationTabEvent.NativeFieldInfoPtr_field_Private_Direction_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NavigationTabEvent>.NativeClassPtr, "<direction>k__BackingField");
			NavigationTabEvent.NativeMethodInfoPtr_set_direction_Private_set_Void_Direction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NavigationTabEvent>.NativeClassPtr, 100666440);
			NavigationTabEvent.NativeMethodInfoPtr_DetermineMoveDirection_Internal_Static_Direction_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NavigationTabEvent>.NativeClassPtr, 100666441);
			NavigationTabEvent.NativeMethodInfoPtr_GetPooled_Public_Static_NavigationTabEvent_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NavigationTabEvent>.NativeClassPtr, 100666442);
			NavigationTabEvent.NativeMethodInfoPtr_Init_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NavigationTabEvent>.NativeClassPtr, 100666443);
			NavigationTabEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NavigationTabEvent>.NativeClassPtr, 100666444);
		}

		// Token: 0x06001B0C RID: 6924 RVA: 0x00080C58 File Offset: 0x0007EE58
		public NavigationTabEvent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700081A RID: 2074
		// (get) Token: 0x06001B0D RID: 6925 RVA: 0x00080C64 File Offset: 0x0007EE64
		// (set) Token: 0x06001B0E RID: 6926 RVA: 0x00080C8C File Offset: 0x0007EE8C
		public unsafe NavigationTabEvent.Direction field_Private_Direction_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NavigationTabEvent.NativeFieldInfoPtr_field_Private_Direction_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NavigationTabEvent.NativeFieldInfoPtr_field_Private_Direction_0)) = value;
			}
		}

		// Token: 0x040012A0 RID: 4768
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Direction_0;

		// Token: 0x040012A1 RID: 4769
		private static readonly IntPtr NativeMethodInfoPtr_set_direction_Private_set_Void_Direction_0;

		// Token: 0x040012A2 RID: 4770
		private static readonly IntPtr NativeMethodInfoPtr_DetermineMoveDirection_Internal_Static_Direction_Int32_0;

		// Token: 0x040012A3 RID: 4771
		private static readonly IntPtr NativeMethodInfoPtr_GetPooled_Public_Static_NavigationTabEvent_Int32_0;

		// Token: 0x040012A4 RID: 4772
		private static readonly IntPtr NativeMethodInfoPtr_Init_Protected_Virtual_Void_0;

		// Token: 0x040012A5 RID: 4773
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000210 RID: 528
		public enum Direction
		{
			// Token: 0x040012A7 RID: 4775
			None,
			// Token: 0x040012A8 RID: 4776
			Next,
			// Token: 0x040012A9 RID: 4777
			Previous
		}
	}
}
