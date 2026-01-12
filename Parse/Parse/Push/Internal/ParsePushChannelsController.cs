using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Threading;
using Il2CppSystem.Threading.Tasks;

namespace Parse.Push.Internal
{
	// Token: 0x020000C0 RID: 192
	public class ParsePushChannelsController : Object
	{
		// Token: 0x060006DB RID: 1755 RVA: 0x000254C0 File Offset: 0x000236C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1019352, XrefRangeEnd = 1019363, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task SubscribeAsync(IEnumerable<string> channels, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(channels);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePushChannelsController.NativeMethodInfoPtr_SubscribeAsync_Public_Virtual_Final_New_Task_IEnumerable_1_String_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x060006DC RID: 1756 RVA: 0x0002554C File Offset: 0x0002374C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1019363, XrefRangeEnd = 1019374, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task UnsubscribeAsync(IEnumerable<string> channels, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(channels);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePushChannelsController.NativeMethodInfoPtr_UnsubscribeAsync_Public_Virtual_Final_New_Task_IEnumerable_1_String_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x060006DD RID: 1757 RVA: 0x000255D8 File Offset: 0x000237D8
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParsePushChannelsController()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParsePushChannelsController>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePushChannelsController.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006DE RID: 1758 RVA: 0x00025624 File Offset: 0x00023824
		// Note: this type is marked as 'beforefieldinit'.
		static ParsePushChannelsController()
		{
			Il2CppClassPointerStore<ParsePushChannelsController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Push.Internal", "ParsePushChannelsController");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParsePushChannelsController>.NativeClassPtr);
			ParsePushChannelsController.NativeMethodInfoPtr_SubscribeAsync_Public_Virtual_Final_New_Task_IEnumerable_1_String_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePushChannelsController>.NativeClassPtr, 100664140);
			ParsePushChannelsController.NativeMethodInfoPtr_UnsubscribeAsync_Public_Virtual_Final_New_Task_IEnumerable_1_String_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePushChannelsController>.NativeClassPtr, 100664141);
			ParsePushChannelsController.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePushChannelsController>.NativeClassPtr, 100664142);
		}

		// Token: 0x060006DF RID: 1759 RVA: 0x00002409 File Offset: 0x00000609
		public ParsePushChannelsController(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040004DB RID: 1243
		private static readonly IntPtr NativeMethodInfoPtr_SubscribeAsync_Public_Virtual_Final_New_Task_IEnumerable_1_String_CancellationToken_0;

		// Token: 0x040004DC RID: 1244
		private static readonly IntPtr NativeMethodInfoPtr_UnsubscribeAsync_Public_Virtual_Final_New_Task_IEnumerable_1_String_CancellationToken_0;

		// Token: 0x040004DD RID: 1245
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
