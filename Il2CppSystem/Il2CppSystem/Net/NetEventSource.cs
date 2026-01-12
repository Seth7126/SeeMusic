using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Diagnostics.Tracing;

namespace Il2CppSystem.Net
{
	// Token: 0x0200016D RID: 365
	public sealed class NetEventSource : EventSource
	{
		// Token: 0x06001502 RID: 5378 RVA: 0x0006CCCC File Offset: 0x0006AECC
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 588549, RefRangeEnd = 588556, XrefRangeStart = 588528, XrefRangeEnd = 588549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Enter(Object thisOrContextObject, FormattableString formattableString = null, string memberName = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(thisOrContextObject);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(formattableString);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(memberName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NetEventSource.NativeMethodInfoPtr_Enter_Public_Static_Void_Object_FormattableString_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001503 RID: 5379 RVA: 0x0006CD48 File Offset: 0x0006AF48
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 588575, RefRangeEnd = 588578, XrefRangeStart = 588556, XrefRangeEnd = 588575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Enter(Object thisOrContextObject, Object arg0, string memberName = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(thisOrContextObject);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg0);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(memberName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NetEventSource.NativeMethodInfoPtr_Enter_Public_Static_Void_Object_Object_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001504 RID: 5380 RVA: 0x0006CDC4 File Offset: 0x0006AFC4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 588599, RefRangeEnd = 588600, XrefRangeStart = 588578, XrefRangeEnd = 588599, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Enter(Object thisOrContextObject, Object arg0, Object arg1, Object arg2, string memberName = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(thisOrContextObject);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg0);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg1);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg2);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(memberName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NetEventSource.NativeMethodInfoPtr_Enter_Public_Static_Void_Object_Object_Object_Object_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001505 RID: 5381 RVA: 0x0006CE70 File Offset: 0x0006B070
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 588600, XrefRangeEnd = 588603, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Enter(string thisOrContextObject, string memberName, string parameters)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(thisOrContextObject);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(memberName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(parameters);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NetEventSource.NativeMethodInfoPtr_Enter_Private_Void_String_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001506 RID: 5382 RVA: 0x0006CEFC File Offset: 0x0006B0FC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 588624, RefRangeEnd = 588625, XrefRangeStart = 588603, XrefRangeEnd = 588624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Exit(Object thisOrContextObject, FormattableString formattableString = null, string memberName = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(thisOrContextObject);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(formattableString);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(memberName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NetEventSource.NativeMethodInfoPtr_Exit_Public_Static_Void_Object_FormattableString_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001507 RID: 5383 RVA: 0x0006CF78 File Offset: 0x0006B178
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 588625, XrefRangeEnd = 588641, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Exit(Object thisOrContextObject, Object arg0, string memberName = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(thisOrContextObject);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg0);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(memberName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NetEventSource.NativeMethodInfoPtr_Exit_Public_Static_Void_Object_Object_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001508 RID: 5384 RVA: 0x0006CFF4 File Offset: 0x0006B1F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 588641, XrefRangeEnd = 588644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Exit(string thisOrContextObject, string memberName, string result)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(thisOrContextObject);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(memberName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(result);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NetEventSource.NativeMethodInfoPtr_Exit_Private_Void_String_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001509 RID: 5385 RVA: 0x0006D080 File Offset: 0x0006B280
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 588665, RefRangeEnd = 588686, XrefRangeStart = 588644, XrefRangeEnd = 588665, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Info(Object thisOrContextObject, FormattableString formattableString = null, string memberName = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(thisOrContextObject);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(formattableString);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(memberName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NetEventSource.NativeMethodInfoPtr_Info_Public_Static_Void_Object_FormattableString_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600150A RID: 5386 RVA: 0x0006D0FC File Offset: 0x0006B2FC
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 588702, RefRangeEnd = 588712, XrefRangeStart = 588686, XrefRangeEnd = 588702, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Info(Object thisOrContextObject, Object message, string memberName = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(thisOrContextObject);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(message);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(memberName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NetEventSource.NativeMethodInfoPtr_Info_Public_Static_Void_Object_Object_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600150B RID: 5387 RVA: 0x0006D178 File Offset: 0x0006B378
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 588712, XrefRangeEnd = 588715, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Info(string thisOrContextObject, string memberName, string message)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(thisOrContextObject);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(memberName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(message);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NetEventSource.NativeMethodInfoPtr_Info_Private_Void_String_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600150C RID: 5388 RVA: 0x0006D204 File Offset: 0x0006B404
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 588715, XrefRangeEnd = 588731, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Error(Object thisOrContextObject, Object message, string memberName = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(thisOrContextObject);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(message);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(memberName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NetEventSource.NativeMethodInfoPtr_Error_Public_Static_Void_Object_Object_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600150D RID: 5389 RVA: 0x0006D280 File Offset: 0x0006B480
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 588731, XrefRangeEnd = 588734, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ErrorMessage(string thisOrContextObject, string memberName, string message)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(thisOrContextObject);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(memberName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(message);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NetEventSource.NativeMethodInfoPtr_ErrorMessage_Private_Void_String_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600150E RID: 5390 RVA: 0x0006D30C File Offset: 0x0006B50C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 588750, RefRangeEnd = 588756, XrefRangeStart = 588734, XrefRangeEnd = 588750, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Fail(Object thisOrContextObject, Object message, string memberName = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(thisOrContextObject);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(message);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(memberName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NetEventSource.NativeMethodInfoPtr_Fail_Public_Static_Void_Object_Object_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600150F RID: 5391 RVA: 0x0006D388 File Offset: 0x0006B588
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 588756, XrefRangeEnd = 588759, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CriticalFailure(string thisOrContextObject, string memberName, string message)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(thisOrContextObject);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(memberName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(message);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NetEventSource.NativeMethodInfoPtr_CriticalFailure_Private_Void_String_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001510 RID: 5392 RVA: 0x0006D414 File Offset: 0x0006B614
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 588776, RefRangeEnd = 588777, XrefRangeStart = 588759, XrefRangeEnd = 588776, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Associate(Object first, Object second, string memberName = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(first);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(second);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(memberName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NetEventSource.NativeMethodInfoPtr_Associate_Public_Static_Void_Object_Object_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001511 RID: 5393 RVA: 0x0006D490 File Offset: 0x0006B690
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 588777, XrefRangeEnd = 588780, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Associate(string thisOrContextObject, string memberName, string first, string second)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(thisOrContextObject);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(memberName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(first);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(second);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NetEventSource.NativeMethodInfoPtr_Associate_Private_Void_String_String_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000620 RID: 1568
		// (get) Token: 0x06001512 RID: 5394 RVA: 0x0006D534 File Offset: 0x0006B734
		public new unsafe static bool IsEnabled
		{
			[CallerCount(33)]
			[CachedScanResults(RefRangeStart = 588786, RefRangeEnd = 588819, XrefRangeStart = 588780, XrefRangeEnd = 588786, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NetEventSource.NativeMethodInfoPtr_get_IsEnabled_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001513 RID: 5395 RVA: 0x0006D578 File Offset: 0x0006B778
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 588828, RefRangeEnd = 588840, XrefRangeStart = 588819, XrefRangeEnd = 588828, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string IdOf(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NetEventSource.NativeMethodInfoPtr_IdOf_Public_Static_String_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001514 RID: 5396 RVA: 0x0006D5CC File Offset: 0x0006B7CC
		[CallerCount(0)]
		public unsafe static int GetHashCode(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NetEventSource.NativeMethodInfoPtr_GetHashCode_Public_Static_Int32_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001515 RID: 5397 RVA: 0x0006D624 File Offset: 0x0006B824
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 588859, RefRangeEnd = 588868, XrefRangeStart = 588840, XrefRangeEnd = 588859, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object Format(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NetEventSource.NativeMethodInfoPtr_Format_Public_Static_Object_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06001516 RID: 5398 RVA: 0x0006D684 File Offset: 0x0006B884
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 588879, RefRangeEnd = 588882, XrefRangeStart = 588868, XrefRangeEnd = 588879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Format(FormattableString s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NetEventSource.NativeMethodInfoPtr_Format_Private_Static_String_FormattableString_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001517 RID: 5399 RVA: 0x0006D6D8 File Offset: 0x0006B8D8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 588895, RefRangeEnd = 588897, XrefRangeStart = 588882, XrefRangeEnd = 588895, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteEvent(int eventId, string arg1, string arg2, string arg3, string arg4)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref eventId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(arg1);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(arg2);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(arg3);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(arg4);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NetEventSource.NativeMethodInfoPtr_WriteEvent_Private_Void_Int32_String_String_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001518 RID: 5400 RVA: 0x0006D78C File Offset: 0x0006B98C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 588897, XrefRangeEnd = 588898, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NetEventSource()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NetEventSource>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NetEventSource.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001519 RID: 5401 RVA: 0x0006D7D8 File Offset: 0x0006B9D8
		// Note: this type is marked as 'beforefieldinit'.
		static NetEventSource()
		{
			Il2CppClassPointerStore<NetEventSource>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "NetEventSource");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NetEventSource>.NativeClassPtr);
			NetEventSource.NativeFieldInfoPtr_Log = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NetEventSource>.NativeClassPtr, "Log");
			NetEventSource.NativeMethodInfoPtr_Enter_Public_Static_Void_Object_FormattableString_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NetEventSource>.NativeClassPtr, 100666041);
			NetEventSource.NativeMethodInfoPtr_Enter_Public_Static_Void_Object_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NetEventSource>.NativeClassPtr, 100666042);
			NetEventSource.NativeMethodInfoPtr_Enter_Public_Static_Void_Object_Object_Object_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NetEventSource>.NativeClassPtr, 100666043);
			NetEventSource.NativeMethodInfoPtr_Enter_Private_Void_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NetEventSource>.NativeClassPtr, 100666044);
			NetEventSource.NativeMethodInfoPtr_Exit_Public_Static_Void_Object_FormattableString_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NetEventSource>.NativeClassPtr, 100666045);
			NetEventSource.NativeMethodInfoPtr_Exit_Public_Static_Void_Object_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NetEventSource>.NativeClassPtr, 100666046);
			NetEventSource.NativeMethodInfoPtr_Exit_Private_Void_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NetEventSource>.NativeClassPtr, 100666047);
			NetEventSource.NativeMethodInfoPtr_Info_Public_Static_Void_Object_FormattableString_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NetEventSource>.NativeClassPtr, 100666048);
			NetEventSource.NativeMethodInfoPtr_Info_Public_Static_Void_Object_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NetEventSource>.NativeClassPtr, 100666049);
			NetEventSource.NativeMethodInfoPtr_Info_Private_Void_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NetEventSource>.NativeClassPtr, 100666050);
			NetEventSource.NativeMethodInfoPtr_Error_Public_Static_Void_Object_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NetEventSource>.NativeClassPtr, 100666051);
			NetEventSource.NativeMethodInfoPtr_ErrorMessage_Private_Void_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NetEventSource>.NativeClassPtr, 100666052);
			NetEventSource.NativeMethodInfoPtr_Fail_Public_Static_Void_Object_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NetEventSource>.NativeClassPtr, 100666053);
			NetEventSource.NativeMethodInfoPtr_CriticalFailure_Private_Void_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NetEventSource>.NativeClassPtr, 100666054);
			NetEventSource.NativeMethodInfoPtr_Associate_Public_Static_Void_Object_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NetEventSource>.NativeClassPtr, 100666055);
			NetEventSource.NativeMethodInfoPtr_Associate_Private_Void_String_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NetEventSource>.NativeClassPtr, 100666056);
			NetEventSource.NativeMethodInfoPtr_get_IsEnabled_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NetEventSource>.NativeClassPtr, 100666057);
			NetEventSource.NativeMethodInfoPtr_IdOf_Public_Static_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NetEventSource>.NativeClassPtr, 100666058);
			NetEventSource.NativeMethodInfoPtr_GetHashCode_Public_Static_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NetEventSource>.NativeClassPtr, 100666059);
			NetEventSource.NativeMethodInfoPtr_Format_Public_Static_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NetEventSource>.NativeClassPtr, 100666060);
			NetEventSource.NativeMethodInfoPtr_Format_Private_Static_String_FormattableString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NetEventSource>.NativeClassPtr, 100666061);
			NetEventSource.NativeMethodInfoPtr_WriteEvent_Private_Void_Int32_String_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NetEventSource>.NativeClassPtr, 100666062);
			NetEventSource.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NetEventSource>.NativeClassPtr, 100666063);
		}

		// Token: 0x0600151A RID: 5402 RVA: 0x0006D9E8 File Offset: 0x0006BBE8
		public NetEventSource(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700061F RID: 1567
		// (get) Token: 0x0600151B RID: 5403 RVA: 0x0006D9F4 File Offset: 0x0006BBF4
		// (set) Token: 0x0600151C RID: 5404 RVA: 0x0006DA1F File Offset: 0x0006BC1F
		public unsafe static NetEventSource Log
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NetEventSource.NativeFieldInfoPtr_Log, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NetEventSource>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NetEventSource.NativeFieldInfoPtr_Log, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001115 RID: 4373
		private static readonly IntPtr NativeFieldInfoPtr_Log;

		// Token: 0x04001116 RID: 4374
		private static readonly IntPtr NativeMethodInfoPtr_Enter_Public_Static_Void_Object_FormattableString_String_0;

		// Token: 0x04001117 RID: 4375
		private static readonly IntPtr NativeMethodInfoPtr_Enter_Public_Static_Void_Object_Object_String_0;

		// Token: 0x04001118 RID: 4376
		private static readonly IntPtr NativeMethodInfoPtr_Enter_Public_Static_Void_Object_Object_Object_Object_String_0;

		// Token: 0x04001119 RID: 4377
		private static readonly IntPtr NativeMethodInfoPtr_Enter_Private_Void_String_String_String_0;

		// Token: 0x0400111A RID: 4378
		private static readonly IntPtr NativeMethodInfoPtr_Exit_Public_Static_Void_Object_FormattableString_String_0;

		// Token: 0x0400111B RID: 4379
		private static readonly IntPtr NativeMethodInfoPtr_Exit_Public_Static_Void_Object_Object_String_0;

		// Token: 0x0400111C RID: 4380
		private static readonly IntPtr NativeMethodInfoPtr_Exit_Private_Void_String_String_String_0;

		// Token: 0x0400111D RID: 4381
		private static readonly IntPtr NativeMethodInfoPtr_Info_Public_Static_Void_Object_FormattableString_String_0;

		// Token: 0x0400111E RID: 4382
		private static readonly IntPtr NativeMethodInfoPtr_Info_Public_Static_Void_Object_Object_String_0;

		// Token: 0x0400111F RID: 4383
		private static readonly IntPtr NativeMethodInfoPtr_Info_Private_Void_String_String_String_0;

		// Token: 0x04001120 RID: 4384
		private static readonly IntPtr NativeMethodInfoPtr_Error_Public_Static_Void_Object_Object_String_0;

		// Token: 0x04001121 RID: 4385
		private static readonly IntPtr NativeMethodInfoPtr_ErrorMessage_Private_Void_String_String_String_0;

		// Token: 0x04001122 RID: 4386
		private static readonly IntPtr NativeMethodInfoPtr_Fail_Public_Static_Void_Object_Object_String_0;

		// Token: 0x04001123 RID: 4387
		private static readonly IntPtr NativeMethodInfoPtr_CriticalFailure_Private_Void_String_String_String_0;

		// Token: 0x04001124 RID: 4388
		private static readonly IntPtr NativeMethodInfoPtr_Associate_Public_Static_Void_Object_Object_String_0;

		// Token: 0x04001125 RID: 4389
		private static readonly IntPtr NativeMethodInfoPtr_Associate_Private_Void_String_String_String_String_0;

		// Token: 0x04001126 RID: 4390
		private static readonly IntPtr NativeMethodInfoPtr_get_IsEnabled_Public_Static_get_Boolean_0;

		// Token: 0x04001127 RID: 4391
		private static readonly IntPtr NativeMethodInfoPtr_IdOf_Public_Static_String_Object_0;

		// Token: 0x04001128 RID: 4392
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Static_Int32_Object_0;

		// Token: 0x04001129 RID: 4393
		private static readonly IntPtr NativeMethodInfoPtr_Format_Public_Static_Object_Object_0;

		// Token: 0x0400112A RID: 4394
		private static readonly IntPtr NativeMethodInfoPtr_Format_Private_Static_String_FormattableString_0;

		// Token: 0x0400112B RID: 4395
		private static readonly IntPtr NativeMethodInfoPtr_WriteEvent_Private_Void_Int32_String_String_String_String_0;

		// Token: 0x0400112C RID: 4396
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200016E RID: 366
		public class Keywords : Object
		{
			// Token: 0x0600151D RID: 5405 RVA: 0x0006DA34 File Offset: 0x0006BC34
			// Note: this type is marked as 'beforefieldinit'.
			static Keywords()
			{
				Il2CppClassPointerStore<NetEventSource.Keywords>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NetEventSource>.NativeClassPtr, "Keywords");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NetEventSource.Keywords>.NativeClassPtr);
				NetEventSource.Keywords.NativeFieldInfoPtr_Default = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NetEventSource.Keywords>.NativeClassPtr, "Default");
				NetEventSource.Keywords.NativeFieldInfoPtr_Debug = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NetEventSource.Keywords>.NativeClassPtr, "Debug");
				NetEventSource.Keywords.NativeFieldInfoPtr_EnterExit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NetEventSource.Keywords>.NativeClassPtr, "EnterExit");
			}

			// Token: 0x0600151E RID: 5406 RVA: 0x0000257C File Offset: 0x0000077C
			public Keywords(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000621 RID: 1569
			// (get) Token: 0x0600151F RID: 5407 RVA: 0x0006DA9C File Offset: 0x0006BC9C
			// (set) Token: 0x06001520 RID: 5408 RVA: 0x0006DABA File Offset: 0x0006BCBA
			public unsafe static EventKeywords Default
			{
				get
				{
					EventKeywords eventKeywords;
					IL2CPP.il2cpp_field_static_get_value(NetEventSource.Keywords.NativeFieldInfoPtr_Default, (void*)(&eventKeywords));
					return eventKeywords;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(NetEventSource.Keywords.NativeFieldInfoPtr_Default, (void*)(&value));
				}
			}

			// Token: 0x17000622 RID: 1570
			// (get) Token: 0x06001521 RID: 5409 RVA: 0x0006DACC File Offset: 0x0006BCCC
			// (set) Token: 0x06001522 RID: 5410 RVA: 0x0006DAEA File Offset: 0x0006BCEA
			public unsafe static EventKeywords Debug
			{
				get
				{
					EventKeywords eventKeywords;
					IL2CPP.il2cpp_field_static_get_value(NetEventSource.Keywords.NativeFieldInfoPtr_Debug, (void*)(&eventKeywords));
					return eventKeywords;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(NetEventSource.Keywords.NativeFieldInfoPtr_Debug, (void*)(&value));
				}
			}

			// Token: 0x17000623 RID: 1571
			// (get) Token: 0x06001523 RID: 5411 RVA: 0x0006DAFC File Offset: 0x0006BCFC
			// (set) Token: 0x06001524 RID: 5412 RVA: 0x0006DB1A File Offset: 0x0006BD1A
			public unsafe static EventKeywords EnterExit
			{
				get
				{
					EventKeywords eventKeywords;
					IL2CPP.il2cpp_field_static_get_value(NetEventSource.Keywords.NativeFieldInfoPtr_EnterExit, (void*)(&eventKeywords));
					return eventKeywords;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(NetEventSource.Keywords.NativeFieldInfoPtr_EnterExit, (void*)(&value));
				}
			}

			// Token: 0x0400112D RID: 4397
			private static readonly IntPtr NativeFieldInfoPtr_Default;

			// Token: 0x0400112E RID: 4398
			private static readonly IntPtr NativeFieldInfoPtr_Debug;

			// Token: 0x0400112F RID: 4399
			private static readonly IntPtr NativeFieldInfoPtr_EnterExit;
		}
	}
}
