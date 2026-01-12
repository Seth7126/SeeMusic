using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Globalization;
using Il2CppSystem.Runtime.ConstrainedExecution;
using Il2CppSystem.Runtime.Remoting.Contexts;
using Il2CppSystem.Security.Principal;

namespace Il2CppSystem.Threading
{
	// Token: 0x02000292 RID: 658
	public sealed class Thread : CriticalFinalizerObject
	{
		// Token: 0x0600200E RID: 8206 RVA: 0x000BBD5C File Offset: 0x000B9F5C
		[CallerCount(80)]
		[CachedScanResults(RefRangeStart = 1294427, RefRangeEnd = 1294507, XrefRangeStart = 1294418, XrefRangeEnd = 1294427, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Thread(ThreadStart start)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Thread>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(start);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Thread.NativeMethodInfoPtr__ctor_Public_Void_ThreadStart_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600200F RID: 8207 RVA: 0x000BBDC0 File Offset: 0x000B9FC0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1294516, RefRangeEnd = 1294517, XrefRangeStart = 1294507, XrefRangeEnd = 1294516, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Thread(ParameterizedThreadStart start)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Thread>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(start);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Thread.NativeMethodInfoPtr__ctor_Public_Void_ParameterizedThreadStart_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002010 RID: 8208 RVA: 0x000BBE24 File Offset: 0x000BA024
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1294535, RefRangeEnd = 1294536, XrefRangeStart = 1294517, XrefRangeEnd = 1294535, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Thread(ParameterizedThreadStart start, int maxStackSize)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Thread>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(start);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxStackSize;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Thread.NativeMethodInfoPtr__ctor_Public_Void_ParameterizedThreadStart_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002011 RID: 8209 RVA: 0x000BBE9C File Offset: 0x000BA09C
		[CallerCount(82)]
		[CachedScanResults(RefRangeStart = 1294537, RefRangeEnd = 1294619, XrefRangeStart = 1294536, XrefRangeEnd = 1294537, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Thread.NativeMethodInfoPtr_Start_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002012 RID: 8210 RVA: 0x000BBEE0 File Offset: 0x000BA0E0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1294623, RefRangeEnd = 1294625, XrefRangeStart = 1294619, XrefRangeEnd = 1294623, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start(Object parameter)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parameter);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Thread.NativeMethodInfoPtr_Start_Public_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002013 RID: 8211 RVA: 0x000BBF3C File Offset: 0x000BA13C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1294643, RefRangeEnd = 1294645, XrefRangeStart = 1294625, XrefRangeEnd = 1294643, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start(ref StackCrawlMark stackMark)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &stackMark;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Thread.NativeMethodInfoPtr_Start_Private_Void_byref_StackCrawlMark_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002014 RID: 8212 RVA: 0x000BBF94 File Offset: 0x000BA194
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 1294646, RefRangeEnd = 1294656, XrefRangeStart = 1294645, XrefRangeEnd = 1294646, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExecutionContext.Reader GetExecutionContextReader()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Thread.NativeMethodInfoPtr_GetExecutionContextReader_Internal_Reader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new ExecutionContext.Reader(intPtr);
		}

		// Token: 0x1700061D RID: 1565
		// (get) Token: 0x06002015 RID: 8213 RVA: 0x000BBFE0 File Offset: 0x000BA1E0
		// (set) Token: 0x06002016 RID: 8214 RVA: 0x000BC030 File Offset: 0x000BA230
		public unsafe bool ExecutionContextBelongsToCurrentScope
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1063691, RefRangeEnd = 1063695, XrefRangeStart = 1063691, XrefRangeEnd = 1063695, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Thread.NativeMethodInfoPtr_get_ExecutionContextBelongsToCurrentScope_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1294656, RefRangeEnd = 1294659, XrefRangeStart = 1294656, XrefRangeEnd = 1294656, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Thread.NativeMethodInfoPtr_set_ExecutionContextBelongsToCurrentScope_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002017 RID: 8215 RVA: 0x000BC084 File Offset: 0x000BA284
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1294666, RefRangeEnd = 1294674, XrefRangeStart = 1294659, XrefRangeEnd = 1294666, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExecutionContext GetMutableExecutionContext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Thread.NativeMethodInfoPtr_GetMutableExecutionContext_Internal_ExecutionContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExecutionContext>(intPtr3) : null;
		}

		// Token: 0x06002018 RID: 8216 RVA: 0x000BC0DC File Offset: 0x000BA2DC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1294675, RefRangeEnd = 1294677, XrefRangeStart = 1294674, XrefRangeEnd = 1294675, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetExecutionContext(ExecutionContext value, bool belongsToCurrentScope)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref belongsToCurrentScope;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Thread.NativeMethodInfoPtr_SetExecutionContext_Internal_Void_ExecutionContext_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002019 RID: 8217 RVA: 0x000BC148 File Offset: 0x000BA348
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1294675, RefRangeEnd = 1294677, XrefRangeStart = 1294675, XrefRangeEnd = 1294677, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetExecutionContext(ExecutionContext.Reader value, bool belongsToCurrentScope)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref belongsToCurrentScope;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Thread.NativeMethodInfoPtr_SetExecutionContext_Internal_Void_Reader_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600201A RID: 8218 RVA: 0x000BC1BC File Offset: 0x000BA3BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1294677, XrefRangeEnd = 1294678, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool JoinInternal(int millisecondsTimeout)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref millisecondsTimeout;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Thread.NativeMethodInfoPtr_JoinInternal_Private_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600201B RID: 8219 RVA: 0x000BC220 File Offset: 0x000BA420
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 1294679, RefRangeEnd = 1294692, XrefRangeStart = 1294678, XrefRangeEnd = 1294679, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Join()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Thread.NativeMethodInfoPtr_Join_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600201C RID: 8220 RVA: 0x000BC264 File Offset: 0x000BA464
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 1294702, RefRangeEnd = 1294714, XrefRangeStart = 1294692, XrefRangeEnd = 1294702, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Join(int millisecondsTimeout)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref millisecondsTimeout;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Thread.NativeMethodInfoPtr_Join_Public_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600201D RID: 8221 RVA: 0x000BC2C8 File Offset: 0x000BA4C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1294714, XrefRangeEnd = 1294715, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SleepInternal(int millisecondsTimeout)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref millisecondsTimeout;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Thread.NativeMethodInfoPtr_SleepInternal_Private_Static_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600201E RID: 8222 RVA: 0x000BC310 File Offset: 0x000BA510
		[CallerCount(132)]
		[CachedScanResults(RefRangeStart = 1294725, RefRangeEnd = 1294857, XrefRangeStart = 1294715, XrefRangeEnd = 1294725, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Sleep(int millisecondsTimeout)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref millisecondsTimeout;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Thread.NativeMethodInfoPtr_Sleep_Public_Static_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600201F RID: 8223 RVA: 0x000BC358 File Offset: 0x000BA558
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1294862, RefRangeEnd = 1294864, XrefRangeStart = 1294857, XrefRangeEnd = 1294862, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Sleep(TimeSpan timeout)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref timeout;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Thread.NativeMethodInfoPtr_Sleep_Public_Static_Void_TimeSpan_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002020 RID: 8224 RVA: 0x000BC3A0 File Offset: 0x000BA5A0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1294865, RefRangeEnd = 1294868, XrefRangeStart = 1294864, XrefRangeEnd = 1294865, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool YieldInternal()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Thread.NativeMethodInfoPtr_YieldInternal_Private_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002021 RID: 8225 RVA: 0x000BC3E4 File Offset: 0x000BA5E4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1294865, RefRangeEnd = 1294868, XrefRangeStart = 1294865, XrefRangeEnd = 1294868, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Yield()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Thread.NativeMethodInfoPtr_Yield_Public_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002022 RID: 8226 RVA: 0x000BC428 File Offset: 0x000BA628
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1294890, RefRangeEnd = 1294895, XrefRangeStart = 1294868, XrefRangeEnd = 1294890, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetStartHelper(Delegate start, int maxStackSize)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(start);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxStackSize;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Thread.NativeMethodInfoPtr_SetStartHelper_Private_Void_Delegate_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700061E RID: 1566
		// (get) Token: 0x06002023 RID: 8227 RVA: 0x000BC494 File Offset: 0x000BA694
		public unsafe CultureInfo CurrentUICulture
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1294897, RefRangeEnd = 1294898, XrefRangeStart = 1294895, XrefRangeEnd = 1294897, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Thread.NativeMethodInfoPtr_get_CurrentUICulture_Public_get_CultureInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CultureInfo>(intPtr3) : null;
			}
		}

		// Token: 0x06002024 RID: 8228 RVA: 0x000BC4EC File Offset: 0x000BA6EC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1294904, RefRangeEnd = 1294905, XrefRangeStart = 1294898, XrefRangeEnd = 1294904, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CultureInfo GetCurrentUICultureNoAppX()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Thread.NativeMethodInfoPtr_GetCurrentUICultureNoAppX_Internal_CultureInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<CultureInfo>(intPtr3) : null;
		}

		// Token: 0x1700061F RID: 1567
		// (get) Token: 0x06002025 RID: 8229 RVA: 0x000BC544 File Offset: 0x000BA744
		public unsafe CultureInfo CurrentCulture
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1294907, RefRangeEnd = 1294909, XrefRangeStart = 1294905, XrefRangeEnd = 1294907, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Thread.NativeMethodInfoPtr_get_CurrentCulture_Public_get_CultureInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CultureInfo>(intPtr3) : null;
			}
		}

		// Token: 0x06002026 RID: 8230 RVA: 0x000BC59C File Offset: 0x000BA79C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1294915, RefRangeEnd = 1294916, XrefRangeStart = 1294909, XrefRangeEnd = 1294915, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CultureInfo GetCurrentCultureNoAppX()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Thread.NativeMethodInfoPtr_GetCurrentCultureNoAppX_Private_CultureInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<CultureInfo>(intPtr3) : null;
		}

		// Token: 0x06002027 RID: 8231 RVA: 0x000BC5F4 File Offset: 0x000BA7F4
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 1294917, RefRangeEnd = 1294931, XrefRangeStart = 1294916, XrefRangeEnd = 1294917, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MemoryBarrier()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Thread.NativeMethodInfoPtr_MemoryBarrier_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002028 RID: 8232 RVA: 0x000BC628 File Offset: 0x000BA828
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1294931, XrefRangeEnd = 1294932, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ConstructInternalThread()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Thread.NativeMethodInfoPtr_ConstructInternalThread_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000620 RID: 1568
		// (get) Token: 0x06002029 RID: 8233 RVA: 0x000BC66C File Offset: 0x000BA86C
		public unsafe InternalThread Internal
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1294932, XrefRangeEnd = 1294933, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Thread.NativeMethodInfoPtr_get_Internal_Private_get_InternalThread_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<InternalThread>(intPtr3) : null;
			}
		}

		// Token: 0x17000621 RID: 1569
		// (get) Token: 0x0600202A RID: 8234 RVA: 0x000BC6C4 File Offset: 0x000BA8C4
		public unsafe static Context CurrentContext
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 1294934, RefRangeEnd = 1294952, XrefRangeStart = 1294933, XrefRangeEnd = 1294934, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Thread.NativeMethodInfoPtr_get_CurrentContext_Public_Static_get_Context_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Context>(intPtr3) : null;
			}
		}

		// Token: 0x0600202B RID: 8235 RVA: 0x000BC70C File Offset: 0x000BA90C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1294952, XrefRangeEnd = 1294953, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetCurrentThread_icall(ref Thread thread)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(thread);
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Thread.NativeMethodInfoPtr_GetCurrentThread_icall_Private_Static_Void_byref_Thread_0, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				thread = ((intPtr4 == 0) ? null : new Thread(intPtr4));
			}
		}

		// Token: 0x0600202C RID: 8236 RVA: 0x000BC778 File Offset: 0x000BA978
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1294953, XrefRangeEnd = 1294954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Thread GetCurrentThread()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Thread.NativeMethodInfoPtr_GetCurrentThread_Private_Static_Thread_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Thread>(intPtr3) : null;
		}

		// Token: 0x17000622 RID: 1570
		// (get) Token: 0x0600202D RID: 8237 RVA: 0x000BC7C0 File Offset: 0x000BA9C0
		public unsafe static Thread CurrentThread
		{
			[CallerCount(80)]
			[CachedScanResults(RefRangeStart = 1294958, RefRangeEnd = 1295038, XrefRangeStart = 1294954, XrefRangeEnd = 1294958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Thread.NativeMethodInfoPtr_get_CurrentThread_Public_Static_get_Thread_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Thread>(intPtr3) : null;
			}
		}

		// Token: 0x17000623 RID: 1571
		// (get) Token: 0x0600202E RID: 8238 RVA: 0x000BC808 File Offset: 0x000BAA08
		public unsafe static int CurrentThreadId
		{
			[CallerCount(14)]
			[CachedScanResults(RefRangeStart = 1295042, RefRangeEnd = 1295056, XrefRangeStart = 1295038, XrefRangeEnd = 1295042, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Thread.NativeMethodInfoPtr_get_CurrentThreadId_Internal_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600202F RID: 8239 RVA: 0x000BC84C File Offset: 0x000BAA4C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1295057, RefRangeEnd = 1295062, XrefRangeStart = 1295056, XrefRangeEnd = 1295057, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetDomainID()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Thread.NativeMethodInfoPtr_GetDomainID_Public_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002030 RID: 8240 RVA: 0x000BC890 File Offset: 0x000BAA90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1295062, XrefRangeEnd = 1295063, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Thread_internal(MulticastDelegate start)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(start);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Thread.NativeMethodInfoPtr_Thread_internal_Private_Boolean_MulticastDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002031 RID: 8241 RVA: 0x000BC8F8 File Offset: 0x000BAAF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1295063, XrefRangeEnd = 1295066, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Finalize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Thread.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000624 RID: 1572
		// (get) Token: 0x06002032 RID: 8242 RVA: 0x000BC93C File Offset: 0x000BAB3C
		public unsafe bool IsThreadPoolThread
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1295066, XrefRangeEnd = 1295067, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Thread.NativeMethodInfoPtr_get_IsThreadPoolThread_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000625 RID: 1573
		// (get) Token: 0x06002033 RID: 8243 RVA: 0x000BC98C File Offset: 0x000BAB8C
		public unsafe bool IsThreadPoolThreadInternal
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Thread.NativeMethodInfoPtr_get_IsThreadPoolThreadInternal_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000626 RID: 1574
		// (get) Token: 0x06002034 RID: 8244 RVA: 0x000BC9DC File Offset: 0x000BABDC
		public unsafe bool IsAlive
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1295069, RefRangeEnd = 1295073, XrefRangeStart = 1295067, XrefRangeEnd = 1295069, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Thread.NativeMethodInfoPtr_get_IsAlive_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000627 RID: 1575
		// (set) Token: 0x06002035 RID: 8245 RVA: 0x000BCA2C File Offset: 0x000BAC2C
		public unsafe bool IsBackground
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1295086, RefRangeEnd = 1295088, XrefRangeStart = 1295073, XrefRangeEnd = 1295086, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Thread.NativeMethodInfoPtr_set_IsBackground_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002036 RID: 8246 RVA: 0x000BCA80 File Offset: 0x000BAC80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1295088, XrefRangeEnd = 1295089, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetName_icall(InternalThread thread, char* name, int nameLength)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(thread);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nameLength;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Thread.NativeMethodInfoPtr_SetName_icall_Private_Static_Void_InternalThread_ptr_Char_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002037 RID: 8247 RVA: 0x000BCAF8 File Offset: 0x000BACF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1295089, XrefRangeEnd = 1295092, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetName_internal(InternalThread thread, string name)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(thread);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Thread.NativeMethodInfoPtr_SetName_internal_Private_Static_Void_InternalThread_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000628 RID: 1576
		// (set) Token: 0x06002038 RID: 8248 RVA: 0x000BCB5C File Offset: 0x000BAD5C
		public unsafe string Name
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1295092, XrefRangeEnd = 1295096, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Thread.NativeMethodInfoPtr_set_Name_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002039 RID: 8249 RVA: 0x000BCBB8 File Offset: 0x000BADB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1295096, XrefRangeEnd = 1295097, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Abort_internal(InternalThread thread, Object stateInfo)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(thread);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stateInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Thread.NativeMethodInfoPtr_Abort_internal_Private_Static_Void_InternalThread_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600203A RID: 8250 RVA: 0x000BCC1C File Offset: 0x000BAE1C
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 1295099, RefRangeEnd = 1295110, XrefRangeStart = 1295097, XrefRangeEnd = 1295099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Abort()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Thread.NativeMethodInfoPtr_Abort_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600203B RID: 8251 RVA: 0x000BCC60 File Offset: 0x000BAE60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1295110, XrefRangeEnd = 1295111, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SpinWait_nop()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Thread.NativeMethodInfoPtr_SpinWait_nop_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600203C RID: 8252 RVA: 0x000BCC94 File Offset: 0x000BAE94
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1295112, RefRangeEnd = 1295117, XrefRangeStart = 1295111, XrefRangeEnd = 1295112, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SpinWait(int iterations)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref iterations;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Thread.NativeMethodInfoPtr_SpinWait_Public_Static_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600203D RID: 8253 RVA: 0x000BCCDC File Offset: 0x000BAEDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1295117, XrefRangeEnd = 1295126, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StartInternal(Object principal, ref StackCrawlMark stackMark)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(principal);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &stackMark;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Thread.NativeMethodInfoPtr_StartInternal_Private_Void_Object_byref_StackCrawlMark_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600203E RID: 8254 RVA: 0x000BCD4C File Offset: 0x000BAF4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1295126, XrefRangeEnd = 1295127, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetState(InternalThread thread, ThreadState set)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(thread);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref set;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Thread.NativeMethodInfoPtr_SetState_Private_Static_Void_InternalThread_ThreadState_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600203F RID: 8255 RVA: 0x000BCDAC File Offset: 0x000BAFAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1295127, XrefRangeEnd = 1295128, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ClrState(InternalThread thread, ThreadState clr)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(thread);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clr;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Thread.NativeMethodInfoPtr_ClrState_Private_Static_Void_InternalThread_ThreadState_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002040 RID: 8256 RVA: 0x000BCE0C File Offset: 0x000BB00C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1295128, XrefRangeEnd = 1295129, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ThreadState GetState(InternalThread thread)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(thread);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Thread.NativeMethodInfoPtr_GetState_Private_Static_ThreadState_InternalThread_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002041 RID: 8257 RVA: 0x000BCE64 File Offset: 0x000BB064
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1295129, XrefRangeEnd = 1295130, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SystemMaxStackStize()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Thread.NativeMethodInfoPtr_SystemMaxStackStize_Private_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002042 RID: 8258 RVA: 0x000BCEA8 File Offset: 0x000BB0A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1295130, XrefRangeEnd = 1295136, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetProcessDefaultStackSize(int maxStackSize)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref maxStackSize;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Thread.NativeMethodInfoPtr_GetProcessDefaultStackSize_Private_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002043 RID: 8259 RVA: 0x000BCEFC File Offset: 0x000BB0FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1295136, XrefRangeEnd = 1295138, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetStart(MulticastDelegate start, int maxStackSize)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(start);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxStackSize;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Thread.NativeMethodInfoPtr_SetStart_Private_Void_MulticastDelegate_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000629 RID: 1577
		// (get) Token: 0x06002044 RID: 8260 RVA: 0x000BCF68 File Offset: 0x000BB168
		public unsafe int ManagedThreadId
		{
			[CallerCount(52)]
			[CachedScanResults(RefRangeStart = 1295139, RefRangeEnd = 1295191, XrefRangeStart = 1295138, XrefRangeEnd = 1295139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Thread.NativeMethodInfoPtr_get_ManagedThreadId_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002045 RID: 8261 RVA: 0x000BCFB8 File Offset: 0x000BB1B8
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1295198, RefRangeEnd = 1295204, XrefRangeStart = 1295191, XrefRangeEnd = 1295198, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BeginCriticalRegion()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Thread.NativeMethodInfoPtr_BeginCriticalRegion_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002046 RID: 8262 RVA: 0x000BCFEC File Offset: 0x000BB1EC
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1295211, RefRangeEnd = 1295217, XrefRangeStart = 1295204, XrefRangeEnd = 1295211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void EndCriticalRegion()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Thread.NativeMethodInfoPtr_EndCriticalRegion_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002047 RID: 8263 RVA: 0x000BD020 File Offset: 0x000BB220
		[CallerCount(52)]
		[CachedScanResults(RefRangeStart = 1295139, RefRangeEnd = 1295191, XrefRangeStart = 1295139, XrefRangeEnd = 1295191, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Thread.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002048 RID: 8264 RVA: 0x000BD070 File Offset: 0x000BB270
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1295217, XrefRangeEnd = 1295219, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ThreadState ValidateThreadState()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Thread.NativeMethodInfoPtr_ValidateThreadState_Private_ThreadState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002049 RID: 8265 RVA: 0x000BD0C0 File Offset: 0x000BB2C0
		// Note: this type is marked as 'beforefieldinit'.
		static Thread()
		{
			Il2CppClassPointerStore<Thread>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "Thread");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Thread>.NativeClassPtr);
			Thread.NativeFieldInfoPtr_s_LocalDataStoreMgr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Thread>.NativeClassPtr, "s_LocalDataStoreMgr");
			Thread.NativeFieldInfoPtr_s_LocalDataStore = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Thread>.NativeClassPtr, "s_LocalDataStore");
			Thread.NativeFieldInfoPtr_m_CurrentCulture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Thread>.NativeClassPtr, "m_CurrentCulture");
			Thread.NativeFieldInfoPtr_m_CurrentUICulture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Thread>.NativeClassPtr, "m_CurrentUICulture");
			Thread.NativeFieldInfoPtr_s_asyncLocalCurrentCulture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Thread>.NativeClassPtr, "s_asyncLocalCurrentCulture");
			Thread.NativeFieldInfoPtr_s_asyncLocalCurrentUICulture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Thread>.NativeClassPtr, "s_asyncLocalCurrentUICulture");
			Thread.NativeFieldInfoPtr_internal_thread = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Thread>.NativeClassPtr, "internal_thread");
			Thread.NativeFieldInfoPtr_m_ThreadStartArg = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Thread>.NativeClassPtr, "m_ThreadStartArg");
			Thread.NativeFieldInfoPtr_pending_exception = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Thread>.NativeClassPtr, "pending_exception");
			Thread.NativeFieldInfoPtr_current_thread = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Thread>.NativeClassPtr, "current_thread");
			Thread.NativeFieldInfoPtr_m_Delegate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Thread>.NativeClassPtr, "m_Delegate");
			Thread.NativeFieldInfoPtr_m_ExecutionContext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Thread>.NativeClassPtr, "m_ExecutionContext");
			Thread.NativeFieldInfoPtr_m_ExecutionContextBelongsToOuterScope = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Thread>.NativeClassPtr, "m_ExecutionContextBelongsToOuterScope");
			Thread.NativeFieldInfoPtr_principal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Thread>.NativeClassPtr, "principal");
			Thread.NativeFieldInfoPtr_principal_version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Thread>.NativeClassPtr, "principal_version");
			Thread.NativeMethodInfoPtr__ctor_Public_Void_ThreadStart_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Thread>.NativeClassPtr, 100668129);
			Thread.NativeMethodInfoPtr__ctor_Public_Void_ParameterizedThreadStart_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Thread>.NativeClassPtr, 100668130);
			Thread.NativeMethodInfoPtr__ctor_Public_Void_ParameterizedThreadStart_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Thread>.NativeClassPtr, 100668131);
			Thread.NativeMethodInfoPtr_Start_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Thread>.NativeClassPtr, 100668132);
			Thread.NativeMethodInfoPtr_Start_Public_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Thread>.NativeClassPtr, 100668133);
			Thread.NativeMethodInfoPtr_Start_Private_Void_byref_StackCrawlMark_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Thread>.NativeClassPtr, 100668134);
			Thread.NativeMethodInfoPtr_GetExecutionContextReader_Internal_Reader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Thread>.NativeClassPtr, 100668135);
			Thread.NativeMethodInfoPtr_get_ExecutionContextBelongsToCurrentScope_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Thread>.NativeClassPtr, 100668136);
			Thread.NativeMethodInfoPtr_set_ExecutionContextBelongsToCurrentScope_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Thread>.NativeClassPtr, 100668137);
			Thread.NativeMethodInfoPtr_GetMutableExecutionContext_Internal_ExecutionContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Thread>.NativeClassPtr, 100668138);
			Thread.NativeMethodInfoPtr_SetExecutionContext_Internal_Void_ExecutionContext_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Thread>.NativeClassPtr, 100668139);
			Thread.NativeMethodInfoPtr_SetExecutionContext_Internal_Void_Reader_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Thread>.NativeClassPtr, 100668140);
			Thread.NativeMethodInfoPtr_JoinInternal_Private_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Thread>.NativeClassPtr, 100668141);
			Thread.NativeMethodInfoPtr_Join_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Thread>.NativeClassPtr, 100668142);
			Thread.NativeMethodInfoPtr_Join_Public_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Thread>.NativeClassPtr, 100668143);
			Thread.NativeMethodInfoPtr_SleepInternal_Private_Static_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Thread>.NativeClassPtr, 100668144);
			Thread.NativeMethodInfoPtr_Sleep_Public_Static_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Thread>.NativeClassPtr, 100668145);
			Thread.NativeMethodInfoPtr_Sleep_Public_Static_Void_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Thread>.NativeClassPtr, 100668146);
			Thread.NativeMethodInfoPtr_YieldInternal_Private_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Thread>.NativeClassPtr, 100668147);
			Thread.NativeMethodInfoPtr_Yield_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Thread>.NativeClassPtr, 100668148);
			Thread.NativeMethodInfoPtr_SetStartHelper_Private_Void_Delegate_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Thread>.NativeClassPtr, 100668149);
			Thread.NativeMethodInfoPtr_get_CurrentUICulture_Public_get_CultureInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Thread>.NativeClassPtr, 100668150);
			Thread.NativeMethodInfoPtr_GetCurrentUICultureNoAppX_Internal_CultureInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Thread>.NativeClassPtr, 100668151);
			Thread.NativeMethodInfoPtr_get_CurrentCulture_Public_get_CultureInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Thread>.NativeClassPtr, 100668152);
			Thread.NativeMethodInfoPtr_GetCurrentCultureNoAppX_Private_CultureInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Thread>.NativeClassPtr, 100668153);
			Thread.NativeMethodInfoPtr_MemoryBarrier_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Thread>.NativeClassPtr, 100668154);
			Thread.NativeMethodInfoPtr_ConstructInternalThread_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Thread>.NativeClassPtr, 100668155);
			Thread.NativeMethodInfoPtr_get_Internal_Private_get_InternalThread_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Thread>.NativeClassPtr, 100668156);
			Thread.NativeMethodInfoPtr_get_CurrentContext_Public_Static_get_Context_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Thread>.NativeClassPtr, 100668157);
			Thread.NativeMethodInfoPtr_GetCurrentThread_icall_Private_Static_Void_byref_Thread_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Thread>.NativeClassPtr, 100668158);
			Thread.NativeMethodInfoPtr_GetCurrentThread_Private_Static_Thread_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Thread>.NativeClassPtr, 100668159);
			Thread.NativeMethodInfoPtr_get_CurrentThread_Public_Static_get_Thread_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Thread>.NativeClassPtr, 100668160);
			Thread.NativeMethodInfoPtr_get_CurrentThreadId_Internal_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Thread>.NativeClassPtr, 100668161);
			Thread.NativeMethodInfoPtr_GetDomainID_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Thread>.NativeClassPtr, 100668162);
			Thread.NativeMethodInfoPtr_Thread_internal_Private_Boolean_MulticastDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Thread>.NativeClassPtr, 100668163);
			Thread.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Thread>.NativeClassPtr, 100668164);
			Thread.NativeMethodInfoPtr_get_IsThreadPoolThread_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Thread>.NativeClassPtr, 100668165);
			Thread.NativeMethodInfoPtr_get_IsThreadPoolThreadInternal_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Thread>.NativeClassPtr, 100668166);
			Thread.NativeMethodInfoPtr_get_IsAlive_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Thread>.NativeClassPtr, 100668167);
			Thread.NativeMethodInfoPtr_set_IsBackground_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Thread>.NativeClassPtr, 100668168);
			Thread.NativeMethodInfoPtr_SetName_icall_Private_Static_Void_InternalThread_ptr_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Thread>.NativeClassPtr, 100668169);
			Thread.NativeMethodInfoPtr_SetName_internal_Private_Static_Void_InternalThread_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Thread>.NativeClassPtr, 100668170);
			Thread.NativeMethodInfoPtr_set_Name_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Thread>.NativeClassPtr, 100668171);
			Thread.NativeMethodInfoPtr_Abort_internal_Private_Static_Void_InternalThread_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Thread>.NativeClassPtr, 100668172);
			Thread.NativeMethodInfoPtr_Abort_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Thread>.NativeClassPtr, 100668173);
			Thread.NativeMethodInfoPtr_SpinWait_nop_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Thread>.NativeClassPtr, 100668174);
			Thread.NativeMethodInfoPtr_SpinWait_Public_Static_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Thread>.NativeClassPtr, 100668175);
			Thread.NativeMethodInfoPtr_StartInternal_Private_Void_Object_byref_StackCrawlMark_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Thread>.NativeClassPtr, 100668176);
			Thread.NativeMethodInfoPtr_SetState_Private_Static_Void_InternalThread_ThreadState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Thread>.NativeClassPtr, 100668177);
			Thread.NativeMethodInfoPtr_ClrState_Private_Static_Void_InternalThread_ThreadState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Thread>.NativeClassPtr, 100668178);
			Thread.NativeMethodInfoPtr_GetState_Private_Static_ThreadState_InternalThread_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Thread>.NativeClassPtr, 100668179);
			Thread.NativeMethodInfoPtr_SystemMaxStackStize_Private_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Thread>.NativeClassPtr, 100668180);
			Thread.NativeMethodInfoPtr_GetProcessDefaultStackSize_Private_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Thread>.NativeClassPtr, 100668181);
			Thread.NativeMethodInfoPtr_SetStart_Private_Void_MulticastDelegate_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Thread>.NativeClassPtr, 100668182);
			Thread.NativeMethodInfoPtr_get_ManagedThreadId_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Thread>.NativeClassPtr, 100668183);
			Thread.NativeMethodInfoPtr_BeginCriticalRegion_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Thread>.NativeClassPtr, 100668184);
			Thread.NativeMethodInfoPtr_EndCriticalRegion_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Thread>.NativeClassPtr, 100668185);
			Thread.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Thread>.NativeClassPtr, 100668186);
			Thread.NativeMethodInfoPtr_ValidateThreadState_Private_ThreadState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Thread>.NativeClassPtr, 100668187);
		}

		// Token: 0x0600204A RID: 8266 RVA: 0x000474DC File Offset: 0x000456DC
		public Thread(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700060E RID: 1550
		// (get) Token: 0x0600204B RID: 8267 RVA: 0x000BD6B8 File Offset: 0x000BB8B8
		// (set) Token: 0x0600204C RID: 8268 RVA: 0x000BD6E3 File Offset: 0x000BB8E3
		public unsafe static LocalDataStoreMgr s_LocalDataStoreMgr
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Thread.NativeFieldInfoPtr_s_LocalDataStoreMgr, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalDataStoreMgr>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Thread.NativeFieldInfoPtr_s_LocalDataStoreMgr, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700060F RID: 1551
		// (get) Token: 0x0600204D RID: 8269 RVA: 0x000BD6F8 File Offset: 0x000BB8F8
		// (set) Token: 0x0600204E RID: 8270 RVA: 0x000BD723 File Offset: 0x000BB923
		public unsafe static LocalDataStoreHolder s_LocalDataStore
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Thread.NativeFieldInfoPtr_s_LocalDataStore, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalDataStoreHolder>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Thread.NativeFieldInfoPtr_s_LocalDataStore, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000610 RID: 1552
		// (get) Token: 0x0600204F RID: 8271 RVA: 0x000BD738 File Offset: 0x000BB938
		// (set) Token: 0x06002050 RID: 8272 RVA: 0x000BD763 File Offset: 0x000BB963
		public unsafe static CultureInfo m_CurrentCulture
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Thread.NativeFieldInfoPtr_m_CurrentCulture, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CultureInfo>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Thread.NativeFieldInfoPtr_m_CurrentCulture, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000611 RID: 1553
		// (get) Token: 0x06002051 RID: 8273 RVA: 0x000BD778 File Offset: 0x000BB978
		// (set) Token: 0x06002052 RID: 8274 RVA: 0x000BD7A3 File Offset: 0x000BB9A3
		public unsafe static CultureInfo m_CurrentUICulture
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Thread.NativeFieldInfoPtr_m_CurrentUICulture, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CultureInfo>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Thread.NativeFieldInfoPtr_m_CurrentUICulture, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000612 RID: 1554
		// (get) Token: 0x06002053 RID: 8275 RVA: 0x000BD7B8 File Offset: 0x000BB9B8
		// (set) Token: 0x06002054 RID: 8276 RVA: 0x000BD7E3 File Offset: 0x000BB9E3
		public unsafe static AsyncLocal<CultureInfo> s_asyncLocalCurrentCulture
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Thread.NativeFieldInfoPtr_s_asyncLocalCurrentCulture, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncLocal<CultureInfo>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Thread.NativeFieldInfoPtr_s_asyncLocalCurrentCulture, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000613 RID: 1555
		// (get) Token: 0x06002055 RID: 8277 RVA: 0x000BD7F8 File Offset: 0x000BB9F8
		// (set) Token: 0x06002056 RID: 8278 RVA: 0x000BD823 File Offset: 0x000BBA23
		public unsafe static AsyncLocal<CultureInfo> s_asyncLocalCurrentUICulture
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Thread.NativeFieldInfoPtr_s_asyncLocalCurrentUICulture, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncLocal<CultureInfo>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Thread.NativeFieldInfoPtr_s_asyncLocalCurrentUICulture, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000614 RID: 1556
		// (get) Token: 0x06002057 RID: 8279 RVA: 0x000BD838 File Offset: 0x000BBA38
		// (set) Token: 0x06002058 RID: 8280 RVA: 0x000BD86C File Offset: 0x000BBA6C
		public unsafe InternalThread internal_thread
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Thread.NativeFieldInfoPtr_internal_thread);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InternalThread>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Thread.NativeFieldInfoPtr_internal_thread), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000615 RID: 1557
		// (get) Token: 0x06002059 RID: 8281 RVA: 0x000BD894 File Offset: 0x000BBA94
		// (set) Token: 0x0600205A RID: 8282 RVA: 0x000BD8C8 File Offset: 0x000BBAC8
		public unsafe Object m_ThreadStartArg
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Thread.NativeFieldInfoPtr_m_ThreadStartArg);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Thread.NativeFieldInfoPtr_m_ThreadStartArg), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000616 RID: 1558
		// (get) Token: 0x0600205B RID: 8283 RVA: 0x000BD8F0 File Offset: 0x000BBAF0
		// (set) Token: 0x0600205C RID: 8284 RVA: 0x000BD924 File Offset: 0x000BBB24
		public unsafe Object pending_exception
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Thread.NativeFieldInfoPtr_pending_exception);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Thread.NativeFieldInfoPtr_pending_exception), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000617 RID: 1559
		// (get) Token: 0x0600205D RID: 8285 RVA: 0x000BD94C File Offset: 0x000BBB4C
		// (set) Token: 0x0600205E RID: 8286 RVA: 0x000BD977 File Offset: 0x000BBB77
		public unsafe static Thread current_thread
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Thread.NativeFieldInfoPtr_current_thread, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Thread>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Thread.NativeFieldInfoPtr_current_thread, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000618 RID: 1560
		// (get) Token: 0x0600205F RID: 8287 RVA: 0x000BD98C File Offset: 0x000BBB8C
		// (set) Token: 0x06002060 RID: 8288 RVA: 0x000BD9C0 File Offset: 0x000BBBC0
		public unsafe MulticastDelegate m_Delegate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Thread.NativeFieldInfoPtr_m_Delegate);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MulticastDelegate>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Thread.NativeFieldInfoPtr_m_Delegate), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000619 RID: 1561
		// (get) Token: 0x06002061 RID: 8289 RVA: 0x000BD9E8 File Offset: 0x000BBBE8
		// (set) Token: 0x06002062 RID: 8290 RVA: 0x000BDA1C File Offset: 0x000BBC1C
		public unsafe ExecutionContext m_ExecutionContext
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Thread.NativeFieldInfoPtr_m_ExecutionContext);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExecutionContext>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Thread.NativeFieldInfoPtr_m_ExecutionContext), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700061A RID: 1562
		// (get) Token: 0x06002063 RID: 8291 RVA: 0x000BDA44 File Offset: 0x000BBC44
		// (set) Token: 0x06002064 RID: 8292 RVA: 0x000BDA6C File Offset: 0x000BBC6C
		public unsafe bool m_ExecutionContextBelongsToOuterScope
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Thread.NativeFieldInfoPtr_m_ExecutionContextBelongsToOuterScope);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Thread.NativeFieldInfoPtr_m_ExecutionContextBelongsToOuterScope)) = value;
			}
		}

		// Token: 0x1700061B RID: 1563
		// (get) Token: 0x06002065 RID: 8293 RVA: 0x000BDA90 File Offset: 0x000BBC90
		// (set) Token: 0x06002066 RID: 8294 RVA: 0x000BDAC4 File Offset: 0x000BBCC4
		public unsafe IPrincipal principal
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Thread.NativeFieldInfoPtr_principal);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IPrincipal>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Thread.NativeFieldInfoPtr_principal), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700061C RID: 1564
		// (get) Token: 0x06002067 RID: 8295 RVA: 0x000BDAEC File Offset: 0x000BBCEC
		// (set) Token: 0x06002068 RID: 8296 RVA: 0x000BDB14 File Offset: 0x000BBD14
		public unsafe int principal_version
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Thread.NativeFieldInfoPtr_principal_version);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Thread.NativeFieldInfoPtr_principal_version)) = value;
			}
		}

		// Token: 0x04001E9D RID: 7837
		private static readonly IntPtr NativeFieldInfoPtr_s_LocalDataStoreMgr;

		// Token: 0x04001E9E RID: 7838
		private static readonly IntPtr NativeFieldInfoPtr_s_LocalDataStore;

		// Token: 0x04001E9F RID: 7839
		private static readonly IntPtr NativeFieldInfoPtr_m_CurrentCulture;

		// Token: 0x04001EA0 RID: 7840
		private static readonly IntPtr NativeFieldInfoPtr_m_CurrentUICulture;

		// Token: 0x04001EA1 RID: 7841
		private static readonly IntPtr NativeFieldInfoPtr_s_asyncLocalCurrentCulture;

		// Token: 0x04001EA2 RID: 7842
		private static readonly IntPtr NativeFieldInfoPtr_s_asyncLocalCurrentUICulture;

		// Token: 0x04001EA3 RID: 7843
		private static readonly IntPtr NativeFieldInfoPtr_internal_thread;

		// Token: 0x04001EA4 RID: 7844
		private static readonly IntPtr NativeFieldInfoPtr_m_ThreadStartArg;

		// Token: 0x04001EA5 RID: 7845
		private static readonly IntPtr NativeFieldInfoPtr_pending_exception;

		// Token: 0x04001EA6 RID: 7846
		private static readonly IntPtr NativeFieldInfoPtr_current_thread;

		// Token: 0x04001EA7 RID: 7847
		private static readonly IntPtr NativeFieldInfoPtr_m_Delegate;

		// Token: 0x04001EA8 RID: 7848
		private static readonly IntPtr NativeFieldInfoPtr_m_ExecutionContext;

		// Token: 0x04001EA9 RID: 7849
		private static readonly IntPtr NativeFieldInfoPtr_m_ExecutionContextBelongsToOuterScope;

		// Token: 0x04001EAA RID: 7850
		private static readonly IntPtr NativeFieldInfoPtr_principal;

		// Token: 0x04001EAB RID: 7851
		private static readonly IntPtr NativeFieldInfoPtr_principal_version;

		// Token: 0x04001EAC RID: 7852
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ThreadStart_0;

		// Token: 0x04001EAD RID: 7853
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ParameterizedThreadStart_0;

		// Token: 0x04001EAE RID: 7854
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ParameterizedThreadStart_Int32_0;

		// Token: 0x04001EAF RID: 7855
		private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Void_0;

		// Token: 0x04001EB0 RID: 7856
		private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Void_Object_0;

		// Token: 0x04001EB1 RID: 7857
		private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_byref_StackCrawlMark_0;

		// Token: 0x04001EB2 RID: 7858
		private static readonly IntPtr NativeMethodInfoPtr_GetExecutionContextReader_Internal_Reader_0;

		// Token: 0x04001EB3 RID: 7859
		private static readonly IntPtr NativeMethodInfoPtr_get_ExecutionContextBelongsToCurrentScope_Internal_get_Boolean_0;

		// Token: 0x04001EB4 RID: 7860
		private static readonly IntPtr NativeMethodInfoPtr_set_ExecutionContextBelongsToCurrentScope_Internal_set_Void_Boolean_0;

		// Token: 0x04001EB5 RID: 7861
		private static readonly IntPtr NativeMethodInfoPtr_GetMutableExecutionContext_Internal_ExecutionContext_0;

		// Token: 0x04001EB6 RID: 7862
		private static readonly IntPtr NativeMethodInfoPtr_SetExecutionContext_Internal_Void_ExecutionContext_Boolean_0;

		// Token: 0x04001EB7 RID: 7863
		private static readonly IntPtr NativeMethodInfoPtr_SetExecutionContext_Internal_Void_Reader_Boolean_0;

		// Token: 0x04001EB8 RID: 7864
		private static readonly IntPtr NativeMethodInfoPtr_JoinInternal_Private_Boolean_Int32_0;

		// Token: 0x04001EB9 RID: 7865
		private static readonly IntPtr NativeMethodInfoPtr_Join_Public_Void_0;

		// Token: 0x04001EBA RID: 7866
		private static readonly IntPtr NativeMethodInfoPtr_Join_Public_Boolean_Int32_0;

		// Token: 0x04001EBB RID: 7867
		private static readonly IntPtr NativeMethodInfoPtr_SleepInternal_Private_Static_Void_Int32_0;

		// Token: 0x04001EBC RID: 7868
		private static readonly IntPtr NativeMethodInfoPtr_Sleep_Public_Static_Void_Int32_0;

		// Token: 0x04001EBD RID: 7869
		private static readonly IntPtr NativeMethodInfoPtr_Sleep_Public_Static_Void_TimeSpan_0;

		// Token: 0x04001EBE RID: 7870
		private static readonly IntPtr NativeMethodInfoPtr_YieldInternal_Private_Static_Boolean_0;

		// Token: 0x04001EBF RID: 7871
		private static readonly IntPtr NativeMethodInfoPtr_Yield_Public_Static_Boolean_0;

		// Token: 0x04001EC0 RID: 7872
		private static readonly IntPtr NativeMethodInfoPtr_SetStartHelper_Private_Void_Delegate_Int32_0;

		// Token: 0x04001EC1 RID: 7873
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentUICulture_Public_get_CultureInfo_0;

		// Token: 0x04001EC2 RID: 7874
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrentUICultureNoAppX_Internal_CultureInfo_0;

		// Token: 0x04001EC3 RID: 7875
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentCulture_Public_get_CultureInfo_0;

		// Token: 0x04001EC4 RID: 7876
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrentCultureNoAppX_Private_CultureInfo_0;

		// Token: 0x04001EC5 RID: 7877
		private static readonly IntPtr NativeMethodInfoPtr_MemoryBarrier_Public_Static_Void_0;

		// Token: 0x04001EC6 RID: 7878
		private static readonly IntPtr NativeMethodInfoPtr_ConstructInternalThread_Private_Void_0;

		// Token: 0x04001EC7 RID: 7879
		private static readonly IntPtr NativeMethodInfoPtr_get_Internal_Private_get_InternalThread_0;

		// Token: 0x04001EC8 RID: 7880
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentContext_Public_Static_get_Context_0;

		// Token: 0x04001EC9 RID: 7881
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrentThread_icall_Private_Static_Void_byref_Thread_0;

		// Token: 0x04001ECA RID: 7882
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrentThread_Private_Static_Thread_0;

		// Token: 0x04001ECB RID: 7883
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentThread_Public_Static_get_Thread_0;

		// Token: 0x04001ECC RID: 7884
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentThreadId_Internal_Static_get_Int32_0;

		// Token: 0x04001ECD RID: 7885
		private static readonly IntPtr NativeMethodInfoPtr_GetDomainID_Public_Static_Int32_0;

		// Token: 0x04001ECE RID: 7886
		private static readonly IntPtr NativeMethodInfoPtr_Thread_internal_Private_Boolean_MulticastDelegate_0;

		// Token: 0x04001ECF RID: 7887
		private static readonly IntPtr NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0;

		// Token: 0x04001ED0 RID: 7888
		private static readonly IntPtr NativeMethodInfoPtr_get_IsThreadPoolThread_Public_get_Boolean_0;

		// Token: 0x04001ED1 RID: 7889
		private static readonly IntPtr NativeMethodInfoPtr_get_IsThreadPoolThreadInternal_Internal_get_Boolean_0;

		// Token: 0x04001ED2 RID: 7890
		private static readonly IntPtr NativeMethodInfoPtr_get_IsAlive_Public_get_Boolean_0;

		// Token: 0x04001ED3 RID: 7891
		private static readonly IntPtr NativeMethodInfoPtr_set_IsBackground_Public_set_Void_Boolean_0;

		// Token: 0x04001ED4 RID: 7892
		private static readonly IntPtr NativeMethodInfoPtr_SetName_icall_Private_Static_Void_InternalThread_ptr_Char_Int32_0;

		// Token: 0x04001ED5 RID: 7893
		private static readonly IntPtr NativeMethodInfoPtr_SetName_internal_Private_Static_Void_InternalThread_String_0;

		// Token: 0x04001ED6 RID: 7894
		private static readonly IntPtr NativeMethodInfoPtr_set_Name_Public_set_Void_String_0;

		// Token: 0x04001ED7 RID: 7895
		private static readonly IntPtr NativeMethodInfoPtr_Abort_internal_Private_Static_Void_InternalThread_Object_0;

		// Token: 0x04001ED8 RID: 7896
		private static readonly IntPtr NativeMethodInfoPtr_Abort_Public_Void_0;

		// Token: 0x04001ED9 RID: 7897
		private static readonly IntPtr NativeMethodInfoPtr_SpinWait_nop_Private_Static_Void_0;

		// Token: 0x04001EDA RID: 7898
		private static readonly IntPtr NativeMethodInfoPtr_SpinWait_Public_Static_Void_Int32_0;

		// Token: 0x04001EDB RID: 7899
		private static readonly IntPtr NativeMethodInfoPtr_StartInternal_Private_Void_Object_byref_StackCrawlMark_0;

		// Token: 0x04001EDC RID: 7900
		private static readonly IntPtr NativeMethodInfoPtr_SetState_Private_Static_Void_InternalThread_ThreadState_0;

		// Token: 0x04001EDD RID: 7901
		private static readonly IntPtr NativeMethodInfoPtr_ClrState_Private_Static_Void_InternalThread_ThreadState_0;

		// Token: 0x04001EDE RID: 7902
		private static readonly IntPtr NativeMethodInfoPtr_GetState_Private_Static_ThreadState_InternalThread_0;

		// Token: 0x04001EDF RID: 7903
		private static readonly IntPtr NativeMethodInfoPtr_SystemMaxStackStize_Private_Static_Int32_0;

		// Token: 0x04001EE0 RID: 7904
		private static readonly IntPtr NativeMethodInfoPtr_GetProcessDefaultStackSize_Private_Static_Int32_Int32_0;

		// Token: 0x04001EE1 RID: 7905
		private static readonly IntPtr NativeMethodInfoPtr_SetStart_Private_Void_MulticastDelegate_Int32_0;

		// Token: 0x04001EE2 RID: 7906
		private static readonly IntPtr NativeMethodInfoPtr_get_ManagedThreadId_Public_get_Int32_0;

		// Token: 0x04001EE3 RID: 7907
		private static readonly IntPtr NativeMethodInfoPtr_BeginCriticalRegion_Public_Static_Void_0;

		// Token: 0x04001EE4 RID: 7908
		private static readonly IntPtr NativeMethodInfoPtr_EndCriticalRegion_Public_Static_Void_0;

		// Token: 0x04001EE5 RID: 7909
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04001EE6 RID: 7910
		private static readonly IntPtr NativeMethodInfoPtr_ValidateThreadState_Private_ThreadState_0;
	}
}
