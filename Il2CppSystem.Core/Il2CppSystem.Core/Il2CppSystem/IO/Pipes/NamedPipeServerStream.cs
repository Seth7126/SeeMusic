using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMicrosoft.Win32.SafeHandles;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading;
using Il2CppSystem.Threading.Tasks;

namespace Il2CppSystem.IO.Pipes
{
	// Token: 0x02000369 RID: 873
	public sealed class NamedPipeServerStream : PipeStream
	{
		// Token: 0x06001CE6 RID: 7398 RVA: 0x000A237C File Offset: 0x000A057C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 876654, XrefRangeEnd = 876655, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Create(string pipeName, PipeDirection direction, int maxNumberOfServerInstances, PipeTransmissionMode transmissionMode, PipeOptions options, int inBufferSize, int outBufferSize, HandleInheritability inheritability)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(pipeName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref direction;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxNumberOfServerInstances;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref transmissionMode;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inBufferSize;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref outBufferSize;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inheritability;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NamedPipeServerStream.NativeMethodInfoPtr_Create_Private_Void_String_PipeDirection_Int32_PipeTransmissionMode_PipeOptions_Int32_Int32_HandleInheritability_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001CE7 RID: 7399 RVA: 0x000A245C File Offset: 0x000A065C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 876700, RefRangeEnd = 876702, XrefRangeStart = 876655, XrefRangeEnd = 876700, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Create(string pipeName, PipeDirection direction, int maxNumberOfServerInstances, PipeTransmissionMode transmissionMode, PipeOptions options, int inBufferSize, int outBufferSize, PipeSecurity pipeSecurity, HandleInheritability inheritability, PipeAccessRights additionalAccessRights)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(pipeName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref direction;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxNumberOfServerInstances;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref transmissionMode;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inBufferSize;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref outBufferSize;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pipeSecurity);
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inheritability;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref additionalAccessRights;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NamedPipeServerStream.NativeMethodInfoPtr_Create_Private_Void_String_PipeDirection_Int32_PipeTransmissionMode_PipeOptions_Int32_Int32_PipeSecurity_HandleInheritability_PipeAccessRights_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001CE8 RID: 7400 RVA: 0x000A2568 File Offset: 0x000A0768
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 876711, RefRangeEnd = 876717, XrefRangeStart = 876702, XrefRangeEnd = 876711, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WaitForConnection()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NamedPipeServerStream.NativeMethodInfoPtr_WaitForConnection_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001CE9 RID: 7401 RVA: 0x000A25AC File Offset: 0x000A07AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 876717, XrefRangeEnd = 876724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ImpersonateAndTryCode(Object helper)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(helper);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NamedPipeServerStream.NativeMethodInfoPtr_ImpersonateAndTryCode_Private_Static_Void_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001CEA RID: 7402 RVA: 0x000A25F8 File Offset: 0x000A07F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 876724, XrefRangeEnd = 876731, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RevertImpersonationOnBackout(Object helper, bool exceptionThrown)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(helper);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref exceptionThrown;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NamedPipeServerStream.NativeMethodInfoPtr_RevertImpersonationOnBackout_Private_Static_Void_Object_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001CEB RID: 7403 RVA: 0x000A2658 File Offset: 0x000A0858
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 876731, XrefRangeEnd = 876757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task WaitForConnectionCoreAsync(CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NamedPipeServerStream.NativeMethodInfoPtr_WaitForConnectionCoreAsync_Private_Task_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x06001CEC RID: 7404 RVA: 0x000A26CC File Offset: 0x000A08CC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 876758, RefRangeEnd = 876760, XrefRangeStart = 876757, XrefRangeEnd = 876758, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckConnectOperationsServerWithHandle()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NamedPipeServerStream.NativeMethodInfoPtr_CheckConnectOperationsServerWithHandle_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001CED RID: 7405 RVA: 0x000A2710 File Offset: 0x000A0910
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 876761, RefRangeEnd = 876767, XrefRangeStart = 876760, XrefRangeEnd = 876761, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NamedPipeServerStream(string pipeName, PipeDirection direction, int maxNumberOfServerInstances, PipeTransmissionMode transmissionMode, PipeOptions options, int inBufferSize, int outBufferSize)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NamedPipeServerStream>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(pipeName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref direction;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxNumberOfServerInstances;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref transmissionMode;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inBufferSize;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref outBufferSize;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NamedPipeServerStream.NativeMethodInfoPtr__ctor_Public_Void_String_PipeDirection_Int32_PipeTransmissionMode_PipeOptions_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001CEE RID: 7406 RVA: 0x000A27E4 File Offset: 0x000A09E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 876774, RefRangeEnd = 876775, XrefRangeStart = 876767, XrefRangeEnd = 876774, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NamedPipeServerStream(string pipeName, PipeDirection direction, int maxNumberOfServerInstances, PipeTransmissionMode transmissionMode, PipeOptions options, int inBufferSize, int outBufferSize, HandleInheritability inheritability)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NamedPipeServerStream>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(pipeName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref direction;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxNumberOfServerInstances;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref transmissionMode;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inBufferSize;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref outBufferSize;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inheritability;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NamedPipeServerStream.NativeMethodInfoPtr__ctor_Private_Void_String_PipeDirection_Int32_PipeTransmissionMode_PipeOptions_Int32_Int32_HandleInheritability_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001CEF RID: 7407 RVA: 0x000A28CC File Offset: 0x000A0ACC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Finalize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NamedPipeServerStream.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001CF0 RID: 7408 RVA: 0x000A2910 File Offset: 0x000A0B10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 876775, XrefRangeEnd = 876776, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckConnectOperationsServer()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NamedPipeServerStream.NativeMethodInfoPtr_CheckConnectOperationsServer_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001CF1 RID: 7409 RVA: 0x000A2954 File Offset: 0x000A0B54
		// Note: this type is marked as 'beforefieldinit'.
		static NamedPipeServerStream()
		{
			Il2CppClassPointerStore<NamedPipeServerStream>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.IO.Pipes", "NamedPipeServerStream");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NamedPipeServerStream>.NativeClassPtr);
			NamedPipeServerStream.NativeFieldInfoPtr_tryCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NamedPipeServerStream>.NativeClassPtr, "tryCode");
			NamedPipeServerStream.NativeFieldInfoPtr_cleanupCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NamedPipeServerStream>.NativeClassPtr, "cleanupCode");
			NamedPipeServerStream.NativeMethodInfoPtr_Create_Private_Void_String_PipeDirection_Int32_PipeTransmissionMode_PipeOptions_Int32_Int32_HandleInheritability_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NamedPipeServerStream>.NativeClassPtr, 100666885);
			NamedPipeServerStream.NativeMethodInfoPtr_Create_Private_Void_String_PipeDirection_Int32_PipeTransmissionMode_PipeOptions_Int32_Int32_PipeSecurity_HandleInheritability_PipeAccessRights_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NamedPipeServerStream>.NativeClassPtr, 100666886);
			NamedPipeServerStream.NativeMethodInfoPtr_WaitForConnection_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NamedPipeServerStream>.NativeClassPtr, 100666887);
			NamedPipeServerStream.NativeMethodInfoPtr_ImpersonateAndTryCode_Private_Static_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NamedPipeServerStream>.NativeClassPtr, 100666888);
			NamedPipeServerStream.NativeMethodInfoPtr_RevertImpersonationOnBackout_Private_Static_Void_Object_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NamedPipeServerStream>.NativeClassPtr, 100666889);
			NamedPipeServerStream.NativeMethodInfoPtr_WaitForConnectionCoreAsync_Private_Task_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NamedPipeServerStream>.NativeClassPtr, 100666890);
			NamedPipeServerStream.NativeMethodInfoPtr_CheckConnectOperationsServerWithHandle_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NamedPipeServerStream>.NativeClassPtr, 100666891);
			NamedPipeServerStream.NativeMethodInfoPtr__ctor_Public_Void_String_PipeDirection_Int32_PipeTransmissionMode_PipeOptions_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NamedPipeServerStream>.NativeClassPtr, 100666892);
			NamedPipeServerStream.NativeMethodInfoPtr__ctor_Private_Void_String_PipeDirection_Int32_PipeTransmissionMode_PipeOptions_Int32_Int32_HandleInheritability_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NamedPipeServerStream>.NativeClassPtr, 100666893);
			NamedPipeServerStream.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NamedPipeServerStream>.NativeClassPtr, 100666894);
			NamedPipeServerStream.NativeMethodInfoPtr_CheckConnectOperationsServer_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NamedPipeServerStream>.NativeClassPtr, 100666895);
		}

		// Token: 0x06001CF2 RID: 7410 RVA: 0x000A21A4 File Offset: 0x000A03A4
		public NamedPipeServerStream(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000742 RID: 1858
		// (get) Token: 0x06001CF3 RID: 7411 RVA: 0x000A2A88 File Offset: 0x000A0C88
		// (set) Token: 0x06001CF4 RID: 7412 RVA: 0x000A2AB3 File Offset: 0x000A0CB3
		public unsafe static RuntimeHelpers.TryCode tryCode
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NamedPipeServerStream.NativeFieldInfoPtr_tryCode, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RuntimeHelpers.TryCode>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NamedPipeServerStream.NativeFieldInfoPtr_tryCode, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000743 RID: 1859
		// (get) Token: 0x06001CF5 RID: 7413 RVA: 0x000A2AC8 File Offset: 0x000A0CC8
		// (set) Token: 0x06001CF6 RID: 7414 RVA: 0x000A2AF3 File Offset: 0x000A0CF3
		public unsafe static RuntimeHelpers.CleanupCode cleanupCode
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NamedPipeServerStream.NativeFieldInfoPtr_cleanupCode, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RuntimeHelpers.CleanupCode>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NamedPipeServerStream.NativeFieldInfoPtr_cleanupCode, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400138A RID: 5002
		private static readonly IntPtr NativeFieldInfoPtr_tryCode;

		// Token: 0x0400138B RID: 5003
		private static readonly IntPtr NativeFieldInfoPtr_cleanupCode;

		// Token: 0x0400138C RID: 5004
		private static readonly IntPtr NativeMethodInfoPtr_Create_Private_Void_String_PipeDirection_Int32_PipeTransmissionMode_PipeOptions_Int32_Int32_HandleInheritability_0;

		// Token: 0x0400138D RID: 5005
		private static readonly IntPtr NativeMethodInfoPtr_Create_Private_Void_String_PipeDirection_Int32_PipeTransmissionMode_PipeOptions_Int32_Int32_PipeSecurity_HandleInheritability_PipeAccessRights_0;

		// Token: 0x0400138E RID: 5006
		private static readonly IntPtr NativeMethodInfoPtr_WaitForConnection_Public_Void_0;

		// Token: 0x0400138F RID: 5007
		private static readonly IntPtr NativeMethodInfoPtr_ImpersonateAndTryCode_Private_Static_Void_Object_0;

		// Token: 0x04001390 RID: 5008
		private static readonly IntPtr NativeMethodInfoPtr_RevertImpersonationOnBackout_Private_Static_Void_Object_Boolean_0;

		// Token: 0x04001391 RID: 5009
		private static readonly IntPtr NativeMethodInfoPtr_WaitForConnectionCoreAsync_Private_Task_CancellationToken_0;

		// Token: 0x04001392 RID: 5010
		private static readonly IntPtr NativeMethodInfoPtr_CheckConnectOperationsServerWithHandle_Private_Void_0;

		// Token: 0x04001393 RID: 5011
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_PipeDirection_Int32_PipeTransmissionMode_PipeOptions_Int32_Int32_0;

		// Token: 0x04001394 RID: 5012
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_String_PipeDirection_Int32_PipeTransmissionMode_PipeOptions_Int32_Int32_HandleInheritability_0;

		// Token: 0x04001395 RID: 5013
		private static readonly IntPtr NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0;

		// Token: 0x04001396 RID: 5014
		private static readonly IntPtr NativeMethodInfoPtr_CheckConnectOperationsServer_Private_Void_0;

		// Token: 0x0200036A RID: 874
		public class ExecuteHelper : Object
		{
			// Token: 0x06001CF7 RID: 7415 RVA: 0x000A2B08 File Offset: 0x000A0D08
			// Note: this type is marked as 'beforefieldinit'.
			static ExecuteHelper()
			{
				Il2CppClassPointerStore<NamedPipeServerStream.ExecuteHelper>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NamedPipeServerStream>.NativeClassPtr, "ExecuteHelper");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NamedPipeServerStream.ExecuteHelper>.NativeClassPtr);
				NamedPipeServerStream.ExecuteHelper.NativeFieldInfoPtr__userCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NamedPipeServerStream.ExecuteHelper>.NativeClassPtr, "_userCode");
				NamedPipeServerStream.ExecuteHelper.NativeFieldInfoPtr__handle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NamedPipeServerStream.ExecuteHelper>.NativeClassPtr, "_handle");
				NamedPipeServerStream.ExecuteHelper.NativeFieldInfoPtr__mustRevert = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NamedPipeServerStream.ExecuteHelper>.NativeClassPtr, "_mustRevert");
				NamedPipeServerStream.ExecuteHelper.NativeFieldInfoPtr__impersonateErrorCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NamedPipeServerStream.ExecuteHelper>.NativeClassPtr, "_impersonateErrorCode");
				NamedPipeServerStream.ExecuteHelper.NativeFieldInfoPtr__revertImpersonateErrorCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NamedPipeServerStream.ExecuteHelper>.NativeClassPtr, "_revertImpersonateErrorCode");
			}

			// Token: 0x06001CF8 RID: 7416 RVA: 0x00002075 File Offset: 0x00000275
			public ExecuteHelper(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000744 RID: 1860
			// (get) Token: 0x06001CF9 RID: 7417 RVA: 0x000A2B98 File Offset: 0x000A0D98
			// (set) Token: 0x06001CFA RID: 7418 RVA: 0x000A2BCC File Offset: 0x000A0DCC
			public unsafe PipeStreamImpersonationWorker _userCode
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NamedPipeServerStream.ExecuteHelper.NativeFieldInfoPtr__userCode);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PipeStreamImpersonationWorker>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NamedPipeServerStream.ExecuteHelper.NativeFieldInfoPtr__userCode), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000745 RID: 1861
			// (get) Token: 0x06001CFB RID: 7419 RVA: 0x000A2BF4 File Offset: 0x000A0DF4
			// (set) Token: 0x06001CFC RID: 7420 RVA: 0x000A2C28 File Offset: 0x000A0E28
			public unsafe SafePipeHandle _handle
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NamedPipeServerStream.ExecuteHelper.NativeFieldInfoPtr__handle);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SafePipeHandle>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NamedPipeServerStream.ExecuteHelper.NativeFieldInfoPtr__handle), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000746 RID: 1862
			// (get) Token: 0x06001CFD RID: 7421 RVA: 0x000A2C50 File Offset: 0x000A0E50
			// (set) Token: 0x06001CFE RID: 7422 RVA: 0x000A2C78 File Offset: 0x000A0E78
			public unsafe bool _mustRevert
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NamedPipeServerStream.ExecuteHelper.NativeFieldInfoPtr__mustRevert);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NamedPipeServerStream.ExecuteHelper.NativeFieldInfoPtr__mustRevert)) = value;
				}
			}

			// Token: 0x17000747 RID: 1863
			// (get) Token: 0x06001CFF RID: 7423 RVA: 0x000A2C9C File Offset: 0x000A0E9C
			// (set) Token: 0x06001D00 RID: 7424 RVA: 0x000A2CC4 File Offset: 0x000A0EC4
			public unsafe int _impersonateErrorCode
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NamedPipeServerStream.ExecuteHelper.NativeFieldInfoPtr__impersonateErrorCode);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NamedPipeServerStream.ExecuteHelper.NativeFieldInfoPtr__impersonateErrorCode)) = value;
				}
			}

			// Token: 0x17000748 RID: 1864
			// (get) Token: 0x06001D01 RID: 7425 RVA: 0x000A2CE8 File Offset: 0x000A0EE8
			// (set) Token: 0x06001D02 RID: 7426 RVA: 0x000A2D10 File Offset: 0x000A0F10
			public unsafe int _revertImpersonateErrorCode
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NamedPipeServerStream.ExecuteHelper.NativeFieldInfoPtr__revertImpersonateErrorCode);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NamedPipeServerStream.ExecuteHelper.NativeFieldInfoPtr__revertImpersonateErrorCode)) = value;
				}
			}

			// Token: 0x04001397 RID: 5015
			private static readonly IntPtr NativeFieldInfoPtr__userCode;

			// Token: 0x04001398 RID: 5016
			private static readonly IntPtr NativeFieldInfoPtr__handle;

			// Token: 0x04001399 RID: 5017
			private static readonly IntPtr NativeFieldInfoPtr__mustRevert;

			// Token: 0x0400139A RID: 5018
			private static readonly IntPtr NativeFieldInfoPtr__impersonateErrorCode;

			// Token: 0x0400139B RID: 5019
			private static readonly IntPtr NativeFieldInfoPtr__revertImpersonateErrorCode;
		}
	}
}
