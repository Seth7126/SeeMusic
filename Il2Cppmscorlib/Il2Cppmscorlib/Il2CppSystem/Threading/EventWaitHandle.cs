using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Threading
{
	// Token: 0x02000283 RID: 643
	public class EventWaitHandle : WaitHandle
	{
		// Token: 0x06001F4A RID: 8010 RVA: 0x000B8080 File Offset: 0x000B6280
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1291337, XrefRangeEnd = 1291338, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EventWaitHandle(bool initialState, EventResetMode mode)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EventWaitHandle>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref initialState;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventWaitHandle.NativeMethodInfoPtr__ctor_Public_Void_Boolean_EventResetMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F4B RID: 8011 RVA: 0x000B80F0 File Offset: 0x000B62F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1291353, RefRangeEnd = 1291354, XrefRangeStart = 1291338, XrefRangeEnd = 1291353, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EventWaitHandle(bool initialState, EventResetMode mode, string name)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EventWaitHandle>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref initialState;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mode;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventWaitHandle.NativeMethodInfoPtr__ctor_Public_Void_Boolean_EventResetMode_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F4C RID: 8012 RVA: 0x000B8178 File Offset: 0x000B6378
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1291356, RefRangeEnd = 1291360, XrefRangeStart = 1291354, XrefRangeEnd = 1291356, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventWaitHandle.NativeMethodInfoPtr_Reset_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001F4D RID: 8013 RVA: 0x000B81C8 File Offset: 0x000B63C8
		[CallerCount(30)]
		[CachedScanResults(RefRangeStart = 1291362, RefRangeEnd = 1291392, XrefRangeStart = 1291360, XrefRangeEnd = 1291362, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Set()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventWaitHandle.NativeMethodInfoPtr_Set_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001F4E RID: 8014 RVA: 0x000B8218 File Offset: 0x000B6418
		// Note: this type is marked as 'beforefieldinit'.
		static EventWaitHandle()
		{
			Il2CppClassPointerStore<EventWaitHandle>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "EventWaitHandle");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EventWaitHandle>.NativeClassPtr);
			EventWaitHandle.NativeMethodInfoPtr__ctor_Public_Void_Boolean_EventResetMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventWaitHandle>.NativeClassPtr, 100668021);
			EventWaitHandle.NativeMethodInfoPtr__ctor_Public_Void_Boolean_EventResetMode_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventWaitHandle>.NativeClassPtr, 100668022);
			EventWaitHandle.NativeMethodInfoPtr_Reset_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventWaitHandle>.NativeClassPtr, 100668023);
			EventWaitHandle.NativeMethodInfoPtr_Set_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventWaitHandle>.NativeClassPtr, 100668024);
		}

		// Token: 0x06001F4F RID: 8015 RVA: 0x000B8298 File Offset: 0x000B6498
		public EventWaitHandle(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001E0B RID: 7691
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_EventResetMode_0;

		// Token: 0x04001E0C RID: 7692
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_EventResetMode_String_0;

		// Token: 0x04001E0D RID: 7693
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Boolean_0;

		// Token: 0x04001E0E RID: 7694
		private static readonly IntPtr NativeMethodInfoPtr_Set_Public_Boolean_0;
	}
}
