using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Security.Principal;
using Il2CppSystem.Threading;

namespace Il2CppSystem.IO.Pipes
{
	// Token: 0x02000368 RID: 872
	public sealed class NamedPipeClientStream : PipeStream
	{
		// Token: 0x06001CCF RID: 7375 RVA: 0x000A1C88 File Offset: 0x0009FE88
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 876559, RefRangeEnd = 876561, XrefRangeStart = 876539, XrefRangeEnd = 876559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryConnect(int timeout, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref timeout;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NamedPipeClientStream.NativeMethodInfoPtr_TryConnect_Private_Boolean_Int32_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001CD0 RID: 7376 RVA: 0x000A1D08 File Offset: 0x0009FF08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 876561, XrefRangeEnd = 876585, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ValidateRemotePipeUser()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NamedPipeClientStream.NativeMethodInfoPtr_ValidateRemotePipeUser_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001CD1 RID: 7377 RVA: 0x000A1D4C File Offset: 0x0009FF4C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 876586, RefRangeEnd = 876592, XrefRangeStart = 876585, XrefRangeEnd = 876586, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NamedPipeClientStream(string serverName, string pipeName, PipeDirection direction)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NamedPipeClientStream>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(serverName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(pipeName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref direction;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NamedPipeClientStream.NativeMethodInfoPtr__ctor_Public_Void_String_String_PipeDirection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001CD2 RID: 7378 RVA: 0x000A1DDC File Offset: 0x0009FFDC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 876616, RefRangeEnd = 876617, XrefRangeStart = 876592, XrefRangeEnd = 876616, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NamedPipeClientStream(string serverName, string pipeName, PipeDirection direction, PipeOptions options, TokenImpersonationLevel impersonationLevel, HandleInheritability inheritability)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NamedPipeClientStream>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(serverName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(pipeName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref direction;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref impersonationLevel;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inheritability;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NamedPipeClientStream.NativeMethodInfoPtr__ctor_Public_Void_String_String_PipeDirection_PipeOptions_TokenImpersonationLevel_HandleInheritability_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001CD3 RID: 7379 RVA: 0x000A1EA4 File Offset: 0x000A00A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Finalize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NamedPipeClientStream.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001CD4 RID: 7380 RVA: 0x000A1EE8 File Offset: 0x000A00E8
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 876618, RefRangeEnd = 876624, XrefRangeStart = 876617, XrefRangeEnd = 876618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Connect()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NamedPipeClientStream.NativeMethodInfoPtr_Connect_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001CD5 RID: 7381 RVA: 0x000A1F2C File Offset: 0x000A012C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 876641, RefRangeEnd = 876642, XrefRangeStart = 876624, XrefRangeEnd = 876641, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Connect(int timeout)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref timeout;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NamedPipeClientStream.NativeMethodInfoPtr_Connect_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001CD6 RID: 7382 RVA: 0x000A1F80 File Offset: 0x000A0180
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 876642, XrefRangeEnd = 876654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ConnectInternal(int timeout, CancellationToken cancellationToken, int startTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref timeout;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NamedPipeClientStream.NativeMethodInfoPtr_ConnectInternal_Private_Void_Int32_CancellationToken_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001CD7 RID: 7383 RVA: 0x000A2004 File Offset: 0x000A0204
		[CallerCount(0)]
		public unsafe void CheckConnectOperationsClient()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NamedPipeClientStream.NativeMethodInfoPtr_CheckConnectOperationsClient_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001CD8 RID: 7384 RVA: 0x000A2048 File Offset: 0x000A0248
		// Note: this type is marked as 'beforefieldinit'.
		static NamedPipeClientStream()
		{
			Il2CppClassPointerStore<NamedPipeClientStream>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.IO.Pipes", "NamedPipeClientStream");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NamedPipeClientStream>.NativeClassPtr);
			NamedPipeClientStream.NativeFieldInfoPtr__normalizedPipePath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NamedPipeClientStream>.NativeClassPtr, "_normalizedPipePath");
			NamedPipeClientStream.NativeFieldInfoPtr__impersonationLevel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NamedPipeClientStream>.NativeClassPtr, "_impersonationLevel");
			NamedPipeClientStream.NativeFieldInfoPtr__pipeOptions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NamedPipeClientStream>.NativeClassPtr, "_pipeOptions");
			NamedPipeClientStream.NativeFieldInfoPtr__inheritability = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NamedPipeClientStream>.NativeClassPtr, "_inheritability");
			NamedPipeClientStream.NativeFieldInfoPtr__direction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NamedPipeClientStream>.NativeClassPtr, "_direction");
			NamedPipeClientStream.NativeFieldInfoPtr__access = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NamedPipeClientStream>.NativeClassPtr, "_access");
			NamedPipeClientStream.NativeMethodInfoPtr_TryConnect_Private_Boolean_Int32_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NamedPipeClientStream>.NativeClassPtr, 100666876);
			NamedPipeClientStream.NativeMethodInfoPtr_ValidateRemotePipeUser_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NamedPipeClientStream>.NativeClassPtr, 100666877);
			NamedPipeClientStream.NativeMethodInfoPtr__ctor_Public_Void_String_String_PipeDirection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NamedPipeClientStream>.NativeClassPtr, 100666878);
			NamedPipeClientStream.NativeMethodInfoPtr__ctor_Public_Void_String_String_PipeDirection_PipeOptions_TokenImpersonationLevel_HandleInheritability_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NamedPipeClientStream>.NativeClassPtr, 100666879);
			NamedPipeClientStream.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NamedPipeClientStream>.NativeClassPtr, 100666880);
			NamedPipeClientStream.NativeMethodInfoPtr_Connect_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NamedPipeClientStream>.NativeClassPtr, 100666881);
			NamedPipeClientStream.NativeMethodInfoPtr_Connect_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NamedPipeClientStream>.NativeClassPtr, 100666882);
			NamedPipeClientStream.NativeMethodInfoPtr_ConnectInternal_Private_Void_Int32_CancellationToken_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NamedPipeClientStream>.NativeClassPtr, 100666883);
			NamedPipeClientStream.NativeMethodInfoPtr_CheckConnectOperationsClient_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NamedPipeClientStream>.NativeClassPtr, 100666884);
		}

		// Token: 0x06001CD9 RID: 7385 RVA: 0x000A21A4 File Offset: 0x000A03A4
		public NamedPipeClientStream(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700073C RID: 1852
		// (get) Token: 0x06001CDA RID: 7386 RVA: 0x000A21B0 File Offset: 0x000A03B0
		// (set) Token: 0x06001CDB RID: 7387 RVA: 0x000A21D9 File Offset: 0x000A03D9
		public unsafe string _normalizedPipePath
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NamedPipeClientStream.NativeFieldInfoPtr__normalizedPipePath);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NamedPipeClientStream.NativeFieldInfoPtr__normalizedPipePath), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700073D RID: 1853
		// (get) Token: 0x06001CDC RID: 7388 RVA: 0x000A2200 File Offset: 0x000A0400
		// (set) Token: 0x06001CDD RID: 7389 RVA: 0x000A2228 File Offset: 0x000A0428
		public unsafe TokenImpersonationLevel _impersonationLevel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NamedPipeClientStream.NativeFieldInfoPtr__impersonationLevel);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NamedPipeClientStream.NativeFieldInfoPtr__impersonationLevel)) = value;
			}
		}

		// Token: 0x1700073E RID: 1854
		// (get) Token: 0x06001CDE RID: 7390 RVA: 0x000A224C File Offset: 0x000A044C
		// (set) Token: 0x06001CDF RID: 7391 RVA: 0x000A2274 File Offset: 0x000A0474
		public unsafe PipeOptions _pipeOptions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NamedPipeClientStream.NativeFieldInfoPtr__pipeOptions);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NamedPipeClientStream.NativeFieldInfoPtr__pipeOptions)) = value;
			}
		}

		// Token: 0x1700073F RID: 1855
		// (get) Token: 0x06001CE0 RID: 7392 RVA: 0x000A2298 File Offset: 0x000A0498
		// (set) Token: 0x06001CE1 RID: 7393 RVA: 0x000A22C0 File Offset: 0x000A04C0
		public unsafe HandleInheritability _inheritability
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NamedPipeClientStream.NativeFieldInfoPtr__inheritability);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NamedPipeClientStream.NativeFieldInfoPtr__inheritability)) = value;
			}
		}

		// Token: 0x17000740 RID: 1856
		// (get) Token: 0x06001CE2 RID: 7394 RVA: 0x000A22E4 File Offset: 0x000A04E4
		// (set) Token: 0x06001CE3 RID: 7395 RVA: 0x000A230C File Offset: 0x000A050C
		public unsafe PipeDirection _direction
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NamedPipeClientStream.NativeFieldInfoPtr__direction);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NamedPipeClientStream.NativeFieldInfoPtr__direction)) = value;
			}
		}

		// Token: 0x17000741 RID: 1857
		// (get) Token: 0x06001CE4 RID: 7396 RVA: 0x000A2330 File Offset: 0x000A0530
		// (set) Token: 0x06001CE5 RID: 7397 RVA: 0x000A2358 File Offset: 0x000A0558
		public unsafe int _access
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NamedPipeClientStream.NativeFieldInfoPtr__access);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NamedPipeClientStream.NativeFieldInfoPtr__access)) = value;
			}
		}

		// Token: 0x0400137B RID: 4987
		private static readonly IntPtr NativeFieldInfoPtr__normalizedPipePath;

		// Token: 0x0400137C RID: 4988
		private static readonly IntPtr NativeFieldInfoPtr__impersonationLevel;

		// Token: 0x0400137D RID: 4989
		private static readonly IntPtr NativeFieldInfoPtr__pipeOptions;

		// Token: 0x0400137E RID: 4990
		private static readonly IntPtr NativeFieldInfoPtr__inheritability;

		// Token: 0x0400137F RID: 4991
		private static readonly IntPtr NativeFieldInfoPtr__direction;

		// Token: 0x04001380 RID: 4992
		private static readonly IntPtr NativeFieldInfoPtr__access;

		// Token: 0x04001381 RID: 4993
		private static readonly IntPtr NativeMethodInfoPtr_TryConnect_Private_Boolean_Int32_CancellationToken_0;

		// Token: 0x04001382 RID: 4994
		private static readonly IntPtr NativeMethodInfoPtr_ValidateRemotePipeUser_Private_Void_0;

		// Token: 0x04001383 RID: 4995
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_PipeDirection_0;

		// Token: 0x04001384 RID: 4996
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_PipeDirection_PipeOptions_TokenImpersonationLevel_HandleInheritability_0;

		// Token: 0x04001385 RID: 4997
		private static readonly IntPtr NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0;

		// Token: 0x04001386 RID: 4998
		private static readonly IntPtr NativeMethodInfoPtr_Connect_Public_Void_0;

		// Token: 0x04001387 RID: 4999
		private static readonly IntPtr NativeMethodInfoPtr_Connect_Public_Void_Int32_0;

		// Token: 0x04001388 RID: 5000
		private static readonly IntPtr NativeMethodInfoPtr_ConnectInternal_Private_Void_Int32_CancellationToken_Int32_0;

		// Token: 0x04001389 RID: 5001
		private static readonly IntPtr NativeMethodInfoPtr_CheckConnectOperationsClient_Private_Void_0;
	}
}
