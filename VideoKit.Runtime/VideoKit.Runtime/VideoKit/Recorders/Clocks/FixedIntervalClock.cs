using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace VideoKit.Recorders.Clocks
{
	// Token: 0x02000084 RID: 132
	public sealed class FixedIntervalClock : Object
	{
		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x06000649 RID: 1609 RVA: 0x0001E5A4 File Offset: 0x0001C7A4
		public unsafe long timestamp
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1113334, RefRangeEnd = 1113335, XrefRangeStart = 1113334, XrefRangeEnd = 1113334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FixedIntervalClock.NativeMethodInfoPtr_get_timestamp_Public_Virtual_Final_New_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x0001E5F4 File Offset: 0x0001C7F4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1113336, RefRangeEnd = 1113337, XrefRangeStart = 1113335, XrefRangeEnd = 1113336, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FixedIntervalClock(float framerate, bool autoTick = true)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FixedIntervalClock>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref framerate;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref autoTick;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FixedIntervalClock.NativeMethodInfoPtr__ctor_Public_Void_Single_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600064B RID: 1611 RVA: 0x0001E664 File Offset: 0x0001C864
		[CallerCount(0)]
		public unsafe void Tick()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FixedIntervalClock.NativeMethodInfoPtr_Tick_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x0001E6A8 File Offset: 0x0001C8A8
		// Note: this type is marked as 'beforefieldinit'.
		static FixedIntervalClock()
		{
			Il2CppClassPointerStore<FixedIntervalClock>.NativeClassPtr = IL2CPP.GetIl2CppClass("VideoKit.Runtime.dll", "VideoKit.Recorders.Clocks", "FixedIntervalClock");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FixedIntervalClock>.NativeClassPtr);
			FixedIntervalClock.NativeFieldInfoPtr_interval = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FixedIntervalClock>.NativeClassPtr, "interval");
			FixedIntervalClock.NativeFieldInfoPtr_autoTick = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FixedIntervalClock>.NativeClassPtr, "autoTick");
			FixedIntervalClock.NativeFieldInfoPtr_ticks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FixedIntervalClock>.NativeClassPtr, "ticks");
			FixedIntervalClock.NativeMethodInfoPtr_get_timestamp_Public_Virtual_Final_New_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FixedIntervalClock>.NativeClassPtr, 100663913);
			FixedIntervalClock.NativeMethodInfoPtr__ctor_Public_Void_Single_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FixedIntervalClock>.NativeClassPtr, 100663914);
			FixedIntervalClock.NativeMethodInfoPtr_Tick_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FixedIntervalClock>.NativeClassPtr, 100663915);
		}

		// Token: 0x0600064D RID: 1613 RVA: 0x000030C0 File Offset: 0x000012C0
		public FixedIntervalClock(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x0600064E RID: 1614 RVA: 0x0001E750 File Offset: 0x0001C950
		// (set) Token: 0x0600064F RID: 1615 RVA: 0x0001E778 File Offset: 0x0001C978
		public unsafe double interval
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FixedIntervalClock.NativeFieldInfoPtr_interval);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FixedIntervalClock.NativeFieldInfoPtr_interval)) = value;
			}
		}

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x06000650 RID: 1616 RVA: 0x0001E79C File Offset: 0x0001C99C
		// (set) Token: 0x06000651 RID: 1617 RVA: 0x0001E7C4 File Offset: 0x0001C9C4
		public unsafe bool autoTick
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FixedIntervalClock.NativeFieldInfoPtr_autoTick);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FixedIntervalClock.NativeFieldInfoPtr_autoTick)) = value;
			}
		}

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x06000652 RID: 1618 RVA: 0x0001E7E8 File Offset: 0x0001C9E8
		// (set) Token: 0x06000653 RID: 1619 RVA: 0x0001E810 File Offset: 0x0001CA10
		public unsafe long ticks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FixedIntervalClock.NativeFieldInfoPtr_ticks);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FixedIntervalClock.NativeFieldInfoPtr_ticks)) = value;
			}
		}

		// Token: 0x04000487 RID: 1159
		private static readonly IntPtr NativeFieldInfoPtr_interval;

		// Token: 0x04000488 RID: 1160
		private static readonly IntPtr NativeFieldInfoPtr_autoTick;

		// Token: 0x04000489 RID: 1161
		private static readonly IntPtr NativeFieldInfoPtr_ticks;

		// Token: 0x0400048A RID: 1162
		private static readonly IntPtr NativeMethodInfoPtr_get_timestamp_Public_Virtual_Final_New_get_Int64_0;

		// Token: 0x0400048B RID: 1163
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Single_Boolean_0;

		// Token: 0x0400048C RID: 1164
		private static readonly IntPtr NativeMethodInfoPtr_Tick_Public_Void_0;
	}
}
