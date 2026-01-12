using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x0200020D RID: 525
	public class NavigationMoveEvent : NavigationEventBase<NavigationMoveEvent>
	{
		// Token: 0x06001AF7 RID: 6903 RVA: 0x0008061C File Offset: 0x0007E81C
		[CallerCount(0)]
		public unsafe static NavigationMoveEvent.Direction DetermineMoveDirection(float x, float y, float deadZone = 0.6f)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref deadZone;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NavigationMoveEvent.NativeMethodInfoPtr_DetermineMoveDirection_Internal_Static_Direction_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000818 RID: 2072
		// (get) Token: 0x06001AF8 RID: 6904 RVA: 0x00080698 File Offset: 0x0007E898
		// (set) Token: 0x06001AF9 RID: 6905 RVA: 0x000806E8 File Offset: 0x0007E8E8
		public unsafe NavigationMoveEvent.Direction direction
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NavigationMoveEvent.NativeMethodInfoPtr_get_direction_Public_get_Direction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NavigationMoveEvent.NativeMethodInfoPtr_set_direction_Private_set_Void_Direction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000819 RID: 2073
		// (get) Token: 0x06001B04 RID: 6916 RVA: 0x00003789 File Offset: 0x00001989
		// (set) Token: 0x06001AFA RID: 6906 RVA: 0x0008073C File Offset: 0x0007E93C
		public unsafe Vector2 move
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NavigationMoveEvent.NativeMethodInfoPtr_set_move_Private_set_Void_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001AFB RID: 6907 RVA: 0x00080790 File Offset: 0x0007E990
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 651073, RefRangeEnd = 651075, XrefRangeStart = 651065, XrefRangeEnd = 651073, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static NavigationMoveEvent GetPooled(Vector2 moveVector)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref moveVector;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NavigationMoveEvent.NativeMethodInfoPtr_GetPooled_Public_Static_NavigationMoveEvent_Vector2_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<NavigationMoveEvent>(intPtr3) : null;
			}
		}

		// Token: 0x06001AFC RID: 6908 RVA: 0x000807EC File Offset: 0x0007E9EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 651075, XrefRangeEnd = 651080, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NavigationMoveEvent.NativeMethodInfoPtr_Init_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001AFD RID: 6909 RVA: 0x0008083C File Offset: 0x0007EA3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 651080, XrefRangeEnd = 651083, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NavigationMoveEvent()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NavigationMoveEvent>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NavigationMoveEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001AFE RID: 6910 RVA: 0x00080888 File Offset: 0x0007EA88
		// Note: this type is marked as 'beforefieldinit'.
		static NavigationMoveEvent()
		{
			Il2CppClassPointerStore<NavigationMoveEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "NavigationMoveEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NavigationMoveEvent>.NativeClassPtr);
			NavigationMoveEvent.NativeFieldInfoPtr_field_Private_Direction_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NavigationMoveEvent>.NativeClassPtr, "<direction>k__BackingField");
			NavigationMoveEvent.NativeFieldInfoPtr_field_Private_Vector2_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NavigationMoveEvent>.NativeClassPtr, "<move>k__BackingField");
			NavigationMoveEvent.NativeMethodInfoPtr_DetermineMoveDirection_Internal_Static_Direction_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NavigationMoveEvent>.NativeClassPtr, 100666433);
			NavigationMoveEvent.NativeMethodInfoPtr_get_direction_Public_get_Direction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NavigationMoveEvent>.NativeClassPtr, 100666434);
			NavigationMoveEvent.NativeMethodInfoPtr_set_direction_Private_set_Void_Direction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NavigationMoveEvent>.NativeClassPtr, 100666435);
			NavigationMoveEvent.NativeMethodInfoPtr_set_move_Private_set_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NavigationMoveEvent>.NativeClassPtr, 100666436);
			NavigationMoveEvent.NativeMethodInfoPtr_GetPooled_Public_Static_NavigationMoveEvent_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NavigationMoveEvent>.NativeClassPtr, 100666437);
			NavigationMoveEvent.NativeMethodInfoPtr_Init_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NavigationMoveEvent>.NativeClassPtr, 100666438);
			NavigationMoveEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NavigationMoveEvent>.NativeClassPtr, 100666439);
		}

		// Token: 0x06001AFF RID: 6911 RVA: 0x0008096C File Offset: 0x0007EB6C
		public NavigationMoveEvent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000816 RID: 2070
		// (get) Token: 0x06001B00 RID: 6912 RVA: 0x00080978 File Offset: 0x0007EB78
		// (set) Token: 0x06001B01 RID: 6913 RVA: 0x000809A0 File Offset: 0x0007EBA0
		public unsafe NavigationMoveEvent.Direction field_Private_Direction_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NavigationMoveEvent.NativeFieldInfoPtr_field_Private_Direction_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NavigationMoveEvent.NativeFieldInfoPtr_field_Private_Direction_0)) = value;
			}
		}

		// Token: 0x17000817 RID: 2071
		// (get) Token: 0x06001B02 RID: 6914 RVA: 0x000809C4 File Offset: 0x0007EBC4
		// (set) Token: 0x06001B03 RID: 6915 RVA: 0x000809EC File Offset: 0x0007EBEC
		public new unsafe Vector2 field_Private_Vector2_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NavigationMoveEvent.NativeFieldInfoPtr_field_Private_Vector2_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NavigationMoveEvent.NativeFieldInfoPtr_field_Private_Vector2_0)) = value;
			}
		}

		// Token: 0x06001B05 RID: 6917 RVA: 0x00003789 File Offset: 0x00001989
		public static NavigationMoveEvent GetPooled(NavigationMoveEvent.Direction direction)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x04001291 RID: 4753
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Direction_0;

		// Token: 0x04001292 RID: 4754
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Vector2_0;

		// Token: 0x04001293 RID: 4755
		private static readonly IntPtr NativeMethodInfoPtr_DetermineMoveDirection_Internal_Static_Direction_Single_Single_Single_0;

		// Token: 0x04001294 RID: 4756
		private static readonly IntPtr NativeMethodInfoPtr_get_direction_Public_get_Direction_0;

		// Token: 0x04001295 RID: 4757
		private static readonly IntPtr NativeMethodInfoPtr_set_direction_Private_set_Void_Direction_0;

		// Token: 0x04001296 RID: 4758
		private static readonly IntPtr NativeMethodInfoPtr_set_move_Private_set_Void_Vector2_0;

		// Token: 0x04001297 RID: 4759
		private static readonly IntPtr NativeMethodInfoPtr_GetPooled_Public_Static_NavigationMoveEvent_Vector2_0;

		// Token: 0x04001298 RID: 4760
		private static readonly IntPtr NativeMethodInfoPtr_Init_Protected_Virtual_Void_0;

		// Token: 0x04001299 RID: 4761
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200020E RID: 526
		public enum Direction
		{
			// Token: 0x0400129B RID: 4763
			None,
			// Token: 0x0400129C RID: 4764
			Left,
			// Token: 0x0400129D RID: 4765
			Up,
			// Token: 0x0400129E RID: 4766
			Right,
			// Token: 0x0400129F RID: 4767
			Down
		}
	}
}
