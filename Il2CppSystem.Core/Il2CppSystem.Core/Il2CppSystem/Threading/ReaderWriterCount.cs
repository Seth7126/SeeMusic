using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Threading
{
	// Token: 0x0200037D RID: 893
	public class ReaderWriterCount : Object
	{
		// Token: 0x06001E00 RID: 7680 RVA: 0x000A81C4 File Offset: 0x000A63C4
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ReaderWriterCount()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ReaderWriterCount>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReaderWriterCount.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E01 RID: 7681 RVA: 0x000A8210 File Offset: 0x000A6410
		// Note: this type is marked as 'beforefieldinit'.
		static ReaderWriterCount()
		{
			Il2CppClassPointerStore<ReaderWriterCount>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Threading", "ReaderWriterCount");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ReaderWriterCount>.NativeClassPtr);
			ReaderWriterCount.NativeFieldInfoPtr_lockID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReaderWriterCount>.NativeClassPtr, "lockID");
			ReaderWriterCount.NativeFieldInfoPtr_readercount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReaderWriterCount>.NativeClassPtr, "readercount");
			ReaderWriterCount.NativeFieldInfoPtr_writercount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReaderWriterCount>.NativeClassPtr, "writercount");
			ReaderWriterCount.NativeFieldInfoPtr_upgradecount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReaderWriterCount>.NativeClassPtr, "upgradecount");
			ReaderWriterCount.NativeFieldInfoPtr_next = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReaderWriterCount>.NativeClassPtr, "next");
			ReaderWriterCount.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReaderWriterCount>.NativeClassPtr, 100667018);
		}

		// Token: 0x06001E02 RID: 7682 RVA: 0x00002075 File Offset: 0x00000275
		public ReaderWriterCount(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700078E RID: 1934
		// (get) Token: 0x06001E03 RID: 7683 RVA: 0x000A82B8 File Offset: 0x000A64B8
		// (set) Token: 0x06001E04 RID: 7684 RVA: 0x000A82E0 File Offset: 0x000A64E0
		public unsafe long lockID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReaderWriterCount.NativeFieldInfoPtr_lockID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReaderWriterCount.NativeFieldInfoPtr_lockID)) = value;
			}
		}

		// Token: 0x1700078F RID: 1935
		// (get) Token: 0x06001E05 RID: 7685 RVA: 0x000A8304 File Offset: 0x000A6504
		// (set) Token: 0x06001E06 RID: 7686 RVA: 0x000A832C File Offset: 0x000A652C
		public unsafe int readercount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReaderWriterCount.NativeFieldInfoPtr_readercount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReaderWriterCount.NativeFieldInfoPtr_readercount)) = value;
			}
		}

		// Token: 0x17000790 RID: 1936
		// (get) Token: 0x06001E07 RID: 7687 RVA: 0x000A8350 File Offset: 0x000A6550
		// (set) Token: 0x06001E08 RID: 7688 RVA: 0x000A8378 File Offset: 0x000A6578
		public unsafe int writercount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReaderWriterCount.NativeFieldInfoPtr_writercount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReaderWriterCount.NativeFieldInfoPtr_writercount)) = value;
			}
		}

		// Token: 0x17000791 RID: 1937
		// (get) Token: 0x06001E09 RID: 7689 RVA: 0x000A839C File Offset: 0x000A659C
		// (set) Token: 0x06001E0A RID: 7690 RVA: 0x000A83C4 File Offset: 0x000A65C4
		public unsafe int upgradecount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReaderWriterCount.NativeFieldInfoPtr_upgradecount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReaderWriterCount.NativeFieldInfoPtr_upgradecount)) = value;
			}
		}

		// Token: 0x17000792 RID: 1938
		// (get) Token: 0x06001E0B RID: 7691 RVA: 0x000A83E8 File Offset: 0x000A65E8
		// (set) Token: 0x06001E0C RID: 7692 RVA: 0x000A841C File Offset: 0x000A661C
		public unsafe ReaderWriterCount next
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReaderWriterCount.NativeFieldInfoPtr_next);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ReaderWriterCount>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReaderWriterCount.NativeFieldInfoPtr_next), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400146E RID: 5230
		private static readonly IntPtr NativeFieldInfoPtr_lockID;

		// Token: 0x0400146F RID: 5231
		private static readonly IntPtr NativeFieldInfoPtr_readercount;

		// Token: 0x04001470 RID: 5232
		private static readonly IntPtr NativeFieldInfoPtr_writercount;

		// Token: 0x04001471 RID: 5233
		private static readonly IntPtr NativeFieldInfoPtr_upgradecount;

		// Token: 0x04001472 RID: 5234
		private static readonly IntPtr NativeFieldInfoPtr_next;

		// Token: 0x04001473 RID: 5235
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
