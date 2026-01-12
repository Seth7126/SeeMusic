using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x02000375 RID: 885
	public class EntryWrittenEventArgs : EventArgs
	{
		// Token: 0x060032B9 RID: 12985 RVA: 0x00101D88 File Offset: 0x000FFF88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619732, XrefRangeEnd = 619735, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EntryWrittenEventArgs()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EntryWrittenEventArgs>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EntryWrittenEventArgs.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060032BA RID: 12986 RVA: 0x00101DD4 File Offset: 0x000FFFD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619735, XrefRangeEnd = 619738, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EntryWrittenEventArgs(EventLogEntry entry)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EntryWrittenEventArgs>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(entry);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EntryWrittenEventArgs.NativeMethodInfoPtr__ctor_Public_Void_EventLogEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000F8C RID: 3980
		// (get) Token: 0x060032BB RID: 12987 RVA: 0x00101E38 File Offset: 0x00100038
		public unsafe EventLogEntry Entry
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619738, XrefRangeEnd = 619741, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EntryWrittenEventArgs.NativeMethodInfoPtr_get_Entry_Public_get_EventLogEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<EventLogEntry>(intPtr3) : null;
			}
		}

		// Token: 0x060032BC RID: 12988 RVA: 0x00101E90 File Offset: 0x00100090
		// Note: this type is marked as 'beforefieldinit'.
		static EntryWrittenEventArgs()
		{
			Il2CppClassPointerStore<EntryWrittenEventArgs>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Diagnostics", "EntryWrittenEventArgs");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EntryWrittenEventArgs>.NativeClassPtr);
			EntryWrittenEventArgs.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EntryWrittenEventArgs>.NativeClassPtr, 100669537);
			EntryWrittenEventArgs.NativeMethodInfoPtr__ctor_Public_Void_EventLogEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EntryWrittenEventArgs>.NativeClassPtr, 100669538);
			EntryWrittenEventArgs.NativeMethodInfoPtr_get_Entry_Public_get_EventLogEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EntryWrittenEventArgs>.NativeClassPtr, 100669539);
		}

		// Token: 0x060032BD RID: 12989 RVA: 0x00031148 File Offset: 0x0002F348
		public EntryWrittenEventArgs(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002763 RID: 10083
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04002764 RID: 10084
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_EventLogEntry_0;

		// Token: 0x04002765 RID: 10085
		private static readonly IntPtr NativeMethodInfoPtr_get_Entry_Public_get_EventLogEntry_0;
	}
}
