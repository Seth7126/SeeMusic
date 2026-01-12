using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Threading
{
	// Token: 0x02000291 RID: 657
	public class ThreadHelper : Object
	{
		// Token: 0x06001FFF RID: 8191 RVA: 0x000BB978 File Offset: 0x000B9B78
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ThreadHelper(Delegate start)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ThreadHelper>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(start);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadHelper.NativeMethodInfoPtr__ctor_Internal_Void_Delegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002000 RID: 8192 RVA: 0x000BB9DC File Offset: 0x000B9BDC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetExecutionContextHelper(ExecutionContext ec)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ec);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadHelper.NativeMethodInfoPtr_SetExecutionContextHelper_Internal_Void_ExecutionContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002001 RID: 8193 RVA: 0x000BBA38 File Offset: 0x000B9C38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1294372, XrefRangeEnd = 1294382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThreadStart_Context(Object state)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(state);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadHelper.NativeMethodInfoPtr_ThreadStart_Context_Private_Static_Void_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002002 RID: 8194 RVA: 0x000BBA84 File Offset: 0x000B9C84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1294382, XrefRangeEnd = 1294395, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ThreadStart(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadHelper.NativeMethodInfoPtr_ThreadStart_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002003 RID: 8195 RVA: 0x000BBAE0 File Offset: 0x000B9CE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1294395, XrefRangeEnd = 1294418, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ThreadStart()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadHelper.NativeMethodInfoPtr_ThreadStart_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002004 RID: 8196 RVA: 0x000BBB24 File Offset: 0x000B9D24
		// Note: this type is marked as 'beforefieldinit'.
		static ThreadHelper()
		{
			Il2CppClassPointerStore<ThreadHelper>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "ThreadHelper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ThreadHelper>.NativeClassPtr);
			ThreadHelper.NativeFieldInfoPtr__start = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadHelper>.NativeClassPtr, "_start");
			ThreadHelper.NativeFieldInfoPtr__startArg = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadHelper>.NativeClassPtr, "_startArg");
			ThreadHelper.NativeFieldInfoPtr__executionContext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadHelper>.NativeClassPtr, "_executionContext");
			ThreadHelper.NativeFieldInfoPtr__ccb = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadHelper>.NativeClassPtr, "_ccb");
			ThreadHelper.NativeMethodInfoPtr__ctor_Internal_Void_Delegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadHelper>.NativeClassPtr, 100668123);
			ThreadHelper.NativeMethodInfoPtr_SetExecutionContextHelper_Internal_Void_ExecutionContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadHelper>.NativeClassPtr, 100668124);
			ThreadHelper.NativeMethodInfoPtr_ThreadStart_Context_Private_Static_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadHelper>.NativeClassPtr, 100668125);
			ThreadHelper.NativeMethodInfoPtr_ThreadStart_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadHelper>.NativeClassPtr, 100668126);
			ThreadHelper.NativeMethodInfoPtr_ThreadStart_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadHelper>.NativeClassPtr, 100668127);
		}

		// Token: 0x06002005 RID: 8197 RVA: 0x0000215C File Offset: 0x0000035C
		public ThreadHelper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700060A RID: 1546
		// (get) Token: 0x06002006 RID: 8198 RVA: 0x000BBC08 File Offset: 0x000B9E08
		// (set) Token: 0x06002007 RID: 8199 RVA: 0x000BBC3C File Offset: 0x000B9E3C
		public unsafe Delegate _start
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadHelper.NativeFieldInfoPtr__start);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Delegate>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadHelper.NativeFieldInfoPtr__start), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700060B RID: 1547
		// (get) Token: 0x06002008 RID: 8200 RVA: 0x000BBC64 File Offset: 0x000B9E64
		// (set) Token: 0x06002009 RID: 8201 RVA: 0x000BBC98 File Offset: 0x000B9E98
		public unsafe Object _startArg
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadHelper.NativeFieldInfoPtr__startArg);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadHelper.NativeFieldInfoPtr__startArg), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700060C RID: 1548
		// (get) Token: 0x0600200A RID: 8202 RVA: 0x000BBCC0 File Offset: 0x000B9EC0
		// (set) Token: 0x0600200B RID: 8203 RVA: 0x000BBCF4 File Offset: 0x000B9EF4
		public unsafe ExecutionContext _executionContext
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadHelper.NativeFieldInfoPtr__executionContext);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExecutionContext>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadHelper.NativeFieldInfoPtr__executionContext), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700060D RID: 1549
		// (get) Token: 0x0600200C RID: 8204 RVA: 0x000BBD1C File Offset: 0x000B9F1C
		// (set) Token: 0x0600200D RID: 8205 RVA: 0x000BBD47 File Offset: 0x000B9F47
		public unsafe static ContextCallback _ccb
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ThreadHelper.NativeFieldInfoPtr__ccb, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ContextCallback>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ThreadHelper.NativeFieldInfoPtr__ccb, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001E94 RID: 7828
		private static readonly IntPtr NativeFieldInfoPtr__start;

		// Token: 0x04001E95 RID: 7829
		private static readonly IntPtr NativeFieldInfoPtr__startArg;

		// Token: 0x04001E96 RID: 7830
		private static readonly IntPtr NativeFieldInfoPtr__executionContext;

		// Token: 0x04001E97 RID: 7831
		private static readonly IntPtr NativeFieldInfoPtr__ccb;

		// Token: 0x04001E98 RID: 7832
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Delegate_0;

		// Token: 0x04001E99 RID: 7833
		private static readonly IntPtr NativeMethodInfoPtr_SetExecutionContextHelper_Internal_Void_ExecutionContext_0;

		// Token: 0x04001E9A RID: 7834
		private static readonly IntPtr NativeMethodInfoPtr_ThreadStart_Context_Private_Static_Void_Object_0;

		// Token: 0x04001E9B RID: 7835
		private static readonly IntPtr NativeMethodInfoPtr_ThreadStart_Internal_Void_Object_0;

		// Token: 0x04001E9C RID: 7836
		private static readonly IntPtr NativeMethodInfoPtr_ThreadStart_Internal_Void_0;
	}
}
