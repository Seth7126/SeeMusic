using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.IO;

namespace Il2CppSystem.Net.Security
{
	// Token: 0x02000275 RID: 629
	public class AuthenticatedStream : Stream
	{
		// Token: 0x06002600 RID: 9728 RVA: 0x000BD2C4 File Offset: 0x000BB4C4
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 605766, RefRangeEnd = 605771, XrefRangeStart = 605755, XrefRangeEnd = 605766, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AuthenticatedStream(Stream innerStream, bool leaveInnerStreamOpen)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AuthenticatedStream>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(innerStream);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref leaveInnerStreamOpen;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AuthenticatedStream.NativeMethodInfoPtr__ctor_Protected_Void_Stream_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000C08 RID: 3080
		// (get) Token: 0x06002601 RID: 9729 RVA: 0x000BD33C File Offset: 0x000BB53C
		public unsafe Stream InnerStream
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AuthenticatedStream.NativeMethodInfoPtr_get_InnerStream_Protected_get_Stream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr3) : null;
			}
		}

		// Token: 0x06002602 RID: 9730 RVA: 0x000BD394 File Offset: 0x000BB594
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 605776, RefRangeEnd = 605780, XrefRangeStart = 605771, XrefRangeEnd = 605776, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AuthenticatedStream.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000C09 RID: 3081
		// (get) Token: 0x06002603 RID: 9731 RVA: 0x000BD3F4 File Offset: 0x000BB5F4
		public unsafe virtual bool IsAuthenticated
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AuthenticatedStream.NativeMethodInfoPtr_get_IsAuthenticated_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002604 RID: 9732 RVA: 0x000BD450 File Offset: 0x000BB650
		// Note: this type is marked as 'beforefieldinit'.
		static AuthenticatedStream()
		{
			Il2CppClassPointerStore<AuthenticatedStream>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net.Security", "AuthenticatedStream");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AuthenticatedStream>.NativeClassPtr);
			AuthenticatedStream.NativeFieldInfoPtr__InnerStream = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AuthenticatedStream>.NativeClassPtr, "_InnerStream");
			AuthenticatedStream.NativeFieldInfoPtr__LeaveStreamOpen = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AuthenticatedStream>.NativeClassPtr, "_LeaveStreamOpen");
			AuthenticatedStream.NativeMethodInfoPtr__ctor_Protected_Void_Stream_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AuthenticatedStream>.NativeClassPtr, 100667792);
			AuthenticatedStream.NativeMethodInfoPtr_get_InnerStream_Protected_get_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AuthenticatedStream>.NativeClassPtr, 100667793);
			AuthenticatedStream.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AuthenticatedStream>.NativeClassPtr, 100667794);
			AuthenticatedStream.NativeMethodInfoPtr_get_IsAuthenticated_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AuthenticatedStream>.NativeClassPtr, 100667795);
		}

		// Token: 0x06002605 RID: 9733 RVA: 0x000747E4 File Offset: 0x000729E4
		public AuthenticatedStream(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000C06 RID: 3078
		// (get) Token: 0x06002606 RID: 9734 RVA: 0x000BD4F8 File Offset: 0x000BB6F8
		// (set) Token: 0x06002607 RID: 9735 RVA: 0x000BD52C File Offset: 0x000BB72C
		public unsafe Stream _InnerStream
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AuthenticatedStream.NativeFieldInfoPtr__InnerStream);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AuthenticatedStream.NativeFieldInfoPtr__InnerStream), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C07 RID: 3079
		// (get) Token: 0x06002608 RID: 9736 RVA: 0x000BD554 File Offset: 0x000BB754
		// (set) Token: 0x06002609 RID: 9737 RVA: 0x000BD57C File Offset: 0x000BB77C
		public unsafe bool _LeaveStreamOpen
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AuthenticatedStream.NativeFieldInfoPtr__LeaveStreamOpen);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AuthenticatedStream.NativeFieldInfoPtr__LeaveStreamOpen)) = value;
			}
		}

		// Token: 0x04001E51 RID: 7761
		private static readonly IntPtr NativeFieldInfoPtr__InnerStream;

		// Token: 0x04001E52 RID: 7762
		private static readonly IntPtr NativeFieldInfoPtr__LeaveStreamOpen;

		// Token: 0x04001E53 RID: 7763
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_Stream_Boolean_0;

		// Token: 0x04001E54 RID: 7764
		private static readonly IntPtr NativeMethodInfoPtr_get_InnerStream_Protected_get_Stream_0;

		// Token: 0x04001E55 RID: 7765
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0;

		// Token: 0x04001E56 RID: 7766
		private static readonly IntPtr NativeMethodInfoPtr_get_IsAuthenticated_Public_Abstract_Virtual_New_get_Boolean_0;
	}
}
