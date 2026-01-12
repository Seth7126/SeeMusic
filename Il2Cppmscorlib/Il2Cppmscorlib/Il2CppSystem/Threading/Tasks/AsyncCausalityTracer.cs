using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Threading.Tasks
{
	// Token: 0x02000339 RID: 825
	public static class AsyncCausalityTracer : Object
	{
		// Token: 0x170007C7 RID: 1991
		// (get) Token: 0x060026BC RID: 9916 RVA: 0x000DD18C File Offset: 0x000DB38C
		public unsafe static bool LoggingOn
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncCausalityTracer.NativeMethodInfoPtr_get_LoggingOn_Internal_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060026BD RID: 9917 RVA: 0x000DD1D0 File Offset: 0x000DB3D0
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void TraceOperationCreation(CausalityTraceLevel traceLevel, int taskId, string operationName, ulong relatedContext)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref traceLevel;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref taskId;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(operationName);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref relatedContext;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncCausalityTracer.NativeMethodInfoPtr_TraceOperationCreation_Internal_Static_Void_CausalityTraceLevel_Int32_String_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060026BE RID: 9918 RVA: 0x000DD254 File Offset: 0x000DB454
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void TraceOperationCompletion(CausalityTraceLevel traceLevel, int taskId, AsyncCausalityStatus status)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref traceLevel;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref taskId;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref status;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncCausalityTracer.NativeMethodInfoPtr_TraceOperationCompletion_Internal_Static_Void_CausalityTraceLevel_Int32_AsyncCausalityStatus_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060026BF RID: 9919 RVA: 0x000DD2C0 File Offset: 0x000DB4C0
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void TraceSynchronousWorkStart(CausalityTraceLevel traceLevel, int taskId, CausalitySynchronousWork work)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref traceLevel;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref taskId;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref work;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncCausalityTracer.NativeMethodInfoPtr_TraceSynchronousWorkStart_Internal_Static_Void_CausalityTraceLevel_Int32_CausalitySynchronousWork_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060026C0 RID: 9920 RVA: 0x000DD32C File Offset: 0x000DB52C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void TraceSynchronousWorkCompletion(CausalityTraceLevel traceLevel, CausalitySynchronousWork work)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref traceLevel;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref work;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncCausalityTracer.NativeMethodInfoPtr_TraceSynchronousWorkCompletion_Internal_Static_Void_CausalityTraceLevel_CausalitySynchronousWork_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060026C1 RID: 9921 RVA: 0x000DD384 File Offset: 0x000DB584
		// Note: this type is marked as 'beforefieldinit'.
		static AsyncCausalityTracer()
		{
			Il2CppClassPointerStore<AsyncCausalityTracer>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading.Tasks", "AsyncCausalityTracer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AsyncCausalityTracer>.NativeClassPtr);
			AsyncCausalityTracer.NativeMethodInfoPtr_get_LoggingOn_Internal_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncCausalityTracer>.NativeClassPtr, 100668888);
			AsyncCausalityTracer.NativeMethodInfoPtr_TraceOperationCreation_Internal_Static_Void_CausalityTraceLevel_Int32_String_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncCausalityTracer>.NativeClassPtr, 100668889);
			AsyncCausalityTracer.NativeMethodInfoPtr_TraceOperationCompletion_Internal_Static_Void_CausalityTraceLevel_Int32_AsyncCausalityStatus_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncCausalityTracer>.NativeClassPtr, 100668890);
			AsyncCausalityTracer.NativeMethodInfoPtr_TraceSynchronousWorkStart_Internal_Static_Void_CausalityTraceLevel_Int32_CausalitySynchronousWork_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncCausalityTracer>.NativeClassPtr, 100668891);
			AsyncCausalityTracer.NativeMethodInfoPtr_TraceSynchronousWorkCompletion_Internal_Static_Void_CausalityTraceLevel_CausalitySynchronousWork_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncCausalityTracer>.NativeClassPtr, 100668892);
		}

		// Token: 0x060026C2 RID: 9922 RVA: 0x0000215C File Offset: 0x0000035C
		public AsyncCausalityTracer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002342 RID: 9026
		private static readonly IntPtr NativeMethodInfoPtr_get_LoggingOn_Internal_Static_get_Boolean_0;

		// Token: 0x04002343 RID: 9027
		private static readonly IntPtr NativeMethodInfoPtr_TraceOperationCreation_Internal_Static_Void_CausalityTraceLevel_Int32_String_UInt64_0;

		// Token: 0x04002344 RID: 9028
		private static readonly IntPtr NativeMethodInfoPtr_TraceOperationCompletion_Internal_Static_Void_CausalityTraceLevel_Int32_AsyncCausalityStatus_0;

		// Token: 0x04002345 RID: 9029
		private static readonly IntPtr NativeMethodInfoPtr_TraceSynchronousWorkStart_Internal_Static_Void_CausalityTraceLevel_Int32_CausalitySynchronousWork_0;

		// Token: 0x04002346 RID: 9030
		private static readonly IntPtr NativeMethodInfoPtr_TraceSynchronousWorkCompletion_Internal_Static_Void_CausalityTraceLevel_CausalitySynchronousWork_0;
	}
}
