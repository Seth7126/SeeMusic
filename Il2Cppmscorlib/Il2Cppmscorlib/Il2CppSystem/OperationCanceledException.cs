using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Runtime.Serialization;
using Il2CppSystem.Threading;

namespace Il2CppSystem
{
	// Token: 0x02000134 RID: 308
	[Serializable]
	public class OperationCanceledException : SystemException
	{
		// Token: 0x17000291 RID: 657
		// (get) Token: 0x06000F9F RID: 3999 RVA: 0x0005EB10 File Offset: 0x0005CD10
		// (set) Token: 0x06000FA0 RID: 4000 RVA: 0x0005EB5C File Offset: 0x0005CD5C
		public unsafe CancellationToken CancellationToken
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 365693, RefRangeEnd = 365699, XrefRangeStart = 365693, XrefRangeEnd = 365699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OperationCanceledException.NativeMethodInfoPtr_get_CancellationToken_Public_get_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new CancellationToken(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1241125, XrefRangeEnd = 1241126, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OperationCanceledException.NativeMethodInfoPtr_set_CancellationToken_Private_set_Void_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000FA1 RID: 4001 RVA: 0x0005EBBC File Offset: 0x0005CDBC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1241132, RefRangeEnd = 1241136, XrefRangeStart = 1241126, XrefRangeEnd = 1241132, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OperationCanceledException()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OperationCanceledException>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OperationCanceledException.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FA2 RID: 4002 RVA: 0x0005EC08 File Offset: 0x0005CE08
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1241140, RefRangeEnd = 1241141, XrefRangeStart = 1241136, XrefRangeEnd = 1241140, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OperationCanceledException(string message)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OperationCanceledException>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OperationCanceledException.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000FA3 RID: 4003 RVA: 0x0005EC6C File Offset: 0x0005CE6C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1241148, RefRangeEnd = 1241149, XrefRangeStart = 1241141, XrefRangeEnd = 1241148, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OperationCanceledException(CancellationToken token)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OperationCanceledException>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(token));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OperationCanceledException.NativeMethodInfoPtr__ctor_Public_Void_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000FA4 RID: 4004 RVA: 0x0005ECD4 File Offset: 0x0005CED4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1241154, RefRangeEnd = 1241157, XrefRangeStart = 1241149, XrefRangeEnd = 1241154, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OperationCanceledException(string message, CancellationToken token)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OperationCanceledException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(token));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OperationCanceledException.NativeMethodInfoPtr__ctor_Public_Void_String_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FA5 RID: 4005 RVA: 0x0005ED54 File Offset: 0x0005CF54
		[CallerCount(65)]
		[CachedScanResults(RefRangeStart = 1241161, RefRangeEnd = 1241226, XrefRangeStart = 1241157, XrefRangeEnd = 1241161, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OperationCanceledException(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OperationCanceledException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OperationCanceledException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FA6 RID: 4006 RVA: 0x0005EDD4 File Offset: 0x0005CFD4
		// Note: this type is marked as 'beforefieldinit'.
		static OperationCanceledException()
		{
			Il2CppClassPointerStore<OperationCanceledException>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "OperationCanceledException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OperationCanceledException>.NativeClassPtr);
			OperationCanceledException.NativeFieldInfoPtr__cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OperationCanceledException>.NativeClassPtr, "_cancellationToken");
			OperationCanceledException.NativeMethodInfoPtr_get_CancellationToken_Public_get_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OperationCanceledException>.NativeClassPtr, 100665712);
			OperationCanceledException.NativeMethodInfoPtr_set_CancellationToken_Private_set_Void_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OperationCanceledException>.NativeClassPtr, 100665713);
			OperationCanceledException.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OperationCanceledException>.NativeClassPtr, 100665714);
			OperationCanceledException.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OperationCanceledException>.NativeClassPtr, 100665715);
			OperationCanceledException.NativeMethodInfoPtr__ctor_Public_Void_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OperationCanceledException>.NativeClassPtr, 100665716);
			OperationCanceledException.NativeMethodInfoPtr__ctor_Public_Void_String_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OperationCanceledException>.NativeClassPtr, 100665717);
			OperationCanceledException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OperationCanceledException>.NativeClassPtr, 100665718);
		}

		// Token: 0x06000FA7 RID: 4007 RVA: 0x0000B268 File Offset: 0x00009468
		public OperationCanceledException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x06000FA8 RID: 4008 RVA: 0x0005EEA4 File Offset: 0x0005D0A4
		// (set) Token: 0x06000FA9 RID: 4009 RVA: 0x0005EED6 File Offset: 0x0005D0D6
		public CancellationToken _cancellationToken
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OperationCanceledException.NativeFieldInfoPtr__cancellationToken);
				return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OperationCanceledException.NativeFieldInfoPtr__cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x04000E6C RID: 3692
		private static readonly IntPtr NativeFieldInfoPtr__cancellationToken;

		// Token: 0x04000E6D RID: 3693
		private static readonly IntPtr NativeMethodInfoPtr_get_CancellationToken_Public_get_CancellationToken_0;

		// Token: 0x04000E6E RID: 3694
		private static readonly IntPtr NativeMethodInfoPtr_set_CancellationToken_Private_set_Void_CancellationToken_0;

		// Token: 0x04000E6F RID: 3695
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000E70 RID: 3696
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04000E71 RID: 3697
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_CancellationToken_0;

		// Token: 0x04000E72 RID: 3698
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_CancellationToken_0;

		// Token: 0x04000E73 RID: 3699
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0;
	}
}
