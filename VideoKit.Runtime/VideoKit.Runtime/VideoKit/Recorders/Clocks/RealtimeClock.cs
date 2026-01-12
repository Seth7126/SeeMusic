using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace VideoKit.Recorders.Clocks
{
	// Token: 0x02000086 RID: 134
	public sealed class RealtimeClock : Object
	{
		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x06000657 RID: 1623 RVA: 0x0001E8C0 File Offset: 0x0001CAC0
		public unsafe long timestamp
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RealtimeClock.NativeMethodInfoPtr_get_timestamp_Public_Virtual_Final_New_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x06000658 RID: 1624 RVA: 0x0001E910 File Offset: 0x0001CB10
		// (set) Token: 0x06000659 RID: 1625 RVA: 0x0001E960 File Offset: 0x0001CB60
		public unsafe bool paused
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 517541, RefRangeEnd = 517542, XrefRangeStart = 517541, XrefRangeEnd = 517542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RealtimeClock.NativeMethodInfoPtr_get_paused_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1113340, RefRangeEnd = 1113342, XrefRangeStart = 1113337, XrefRangeEnd = 1113340, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RealtimeClock.NativeMethodInfoPtr_set_paused_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600065A RID: 1626 RVA: 0x0001E9B4 File Offset: 0x0001CBB4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1113344, RefRangeEnd = 1113345, XrefRangeStart = 1113342, XrefRangeEnd = 1113344, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RealtimeClock()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RealtimeClock>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RealtimeClock.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x0600065B RID: 1627 RVA: 0x0001EA00 File Offset: 0x0001CC00
		public unsafe static long CurrentTimestamp
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1113345, XrefRangeEnd = 1113346, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RealtimeClock.NativeMethodInfoPtr_get_CurrentTimestamp_Private_Static_get_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600065C RID: 1628 RVA: 0x0001EA44 File Offset: 0x0001CC44
		// Note: this type is marked as 'beforefieldinit'.
		static RealtimeClock()
		{
			Il2CppClassPointerStore<RealtimeClock>.NativeClassPtr = IL2CPP.GetIl2CppClass("VideoKit.Runtime.dll", "VideoKit.Recorders.Clocks", "RealtimeClock");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RealtimeClock>.NativeClassPtr);
			RealtimeClock.NativeFieldInfoPtr_startTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RealtimeClock>.NativeClassPtr, "startTime");
			RealtimeClock.NativeFieldInfoPtr_isPaused = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RealtimeClock>.NativeClassPtr, "isPaused");
			RealtimeClock.NativeFieldInfoPtr_pauseTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RealtimeClock>.NativeClassPtr, "pauseTime");
			RealtimeClock.NativeMethodInfoPtr_get_timestamp_Public_Virtual_Final_New_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RealtimeClock>.NativeClassPtr, 100663917);
			RealtimeClock.NativeMethodInfoPtr_get_paused_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RealtimeClock>.NativeClassPtr, 100663918);
			RealtimeClock.NativeMethodInfoPtr_set_paused_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RealtimeClock>.NativeClassPtr, 100663919);
			RealtimeClock.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RealtimeClock>.NativeClassPtr, 100663920);
			RealtimeClock.NativeMethodInfoPtr_get_CurrentTimestamp_Private_Static_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RealtimeClock>.NativeClassPtr, 100663921);
		}

		// Token: 0x0600065D RID: 1629 RVA: 0x000030C0 File Offset: 0x000012C0
		public RealtimeClock(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x0600065E RID: 1630 RVA: 0x0001EB14 File Offset: 0x0001CD14
		// (set) Token: 0x0600065F RID: 1631 RVA: 0x0001EB3C File Offset: 0x0001CD3C
		public unsafe long startTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RealtimeClock.NativeFieldInfoPtr_startTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RealtimeClock.NativeFieldInfoPtr_startTime)) = value;
			}
		}

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x06000660 RID: 1632 RVA: 0x0001EB60 File Offset: 0x0001CD60
		// (set) Token: 0x06000661 RID: 1633 RVA: 0x0001EB88 File Offset: 0x0001CD88
		public unsafe bool isPaused
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RealtimeClock.NativeFieldInfoPtr_isPaused);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RealtimeClock.NativeFieldInfoPtr_isPaused)) = value;
			}
		}

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x06000662 RID: 1634 RVA: 0x0001EBAC File Offset: 0x0001CDAC
		// (set) Token: 0x06000663 RID: 1635 RVA: 0x0001EBD4 File Offset: 0x0001CDD4
		public unsafe long pauseTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RealtimeClock.NativeFieldInfoPtr_pauseTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RealtimeClock.NativeFieldInfoPtr_pauseTime)) = value;
			}
		}

		// Token: 0x0400048E RID: 1166
		private static readonly IntPtr NativeFieldInfoPtr_startTime;

		// Token: 0x0400048F RID: 1167
		private static readonly IntPtr NativeFieldInfoPtr_isPaused;

		// Token: 0x04000490 RID: 1168
		private static readonly IntPtr NativeFieldInfoPtr_pauseTime;

		// Token: 0x04000491 RID: 1169
		private static readonly IntPtr NativeMethodInfoPtr_get_timestamp_Public_Virtual_Final_New_get_Int64_0;

		// Token: 0x04000492 RID: 1170
		private static readonly IntPtr NativeMethodInfoPtr_get_paused_Public_get_Boolean_0;

		// Token: 0x04000493 RID: 1171
		private static readonly IntPtr NativeMethodInfoPtr_set_paused_Public_set_Void_Boolean_0;

		// Token: 0x04000494 RID: 1172
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000495 RID: 1173
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentTimestamp_Private_Static_get_Int64_0;
	}
}
