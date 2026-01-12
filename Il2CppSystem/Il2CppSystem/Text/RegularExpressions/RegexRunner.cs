using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Text.RegularExpressions
{
	// Token: 0x020000F9 RID: 249
	public class RegexRunner : Object
	{
		// Token: 0x06000D06 RID: 3334 RVA: 0x00043194 File Offset: 0x00041394
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RegexRunner()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RegexRunner>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexRunner.NativeMethodInfoPtr__ctor_FamOrAssem_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D07 RID: 3335 RVA: 0x000431E0 File Offset: 0x000413E0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 577154, RefRangeEnd = 577155, XrefRangeStart = 577119, XrefRangeEnd = 577154, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Match Scan(Regex regex, string text, int textbeg, int textend, int textstart, int prevlen, bool quick, TimeSpan timeout)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(regex);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(text);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref textbeg;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref textend;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref textstart;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref prevlen;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quick;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timeout;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexRunner.NativeMethodInfoPtr_Scan_FamOrAssem_Match_Regex_String_Int32_Int32_Int32_Int32_Boolean_TimeSpan_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Match>(intPtr3) : null;
		}

		// Token: 0x06000D08 RID: 3336 RVA: 0x000432D8 File Offset: 0x000414D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 577155, XrefRangeEnd = 577156, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StartTimeoutWatch()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexRunner.NativeMethodInfoPtr_StartTimeoutWatch_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D09 RID: 3337 RVA: 0x0004331C File Offset: 0x0004151C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 577157, RefRangeEnd = 577158, XrefRangeStart = 577156, XrefRangeEnd = 577157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckTimeout()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexRunner.NativeMethodInfoPtr_CheckTimeout_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D0A RID: 3338 RVA: 0x00043360 File Offset: 0x00041560
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 577158, XrefRangeEnd = 577159, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DoCheckTimeout()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexRunner.NativeMethodInfoPtr_DoCheckTimeout_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D0B RID: 3339 RVA: 0x000433A4 File Offset: 0x000415A4
		[CallerCount(0)]
		public unsafe virtual void Go()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RegexRunner.NativeMethodInfoPtr_Go_Protected_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D0C RID: 3340 RVA: 0x000433F4 File Offset: 0x000415F4
		[CallerCount(0)]
		public unsafe virtual bool FindFirstChar()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RegexRunner.NativeMethodInfoPtr_FindFirstChar_Protected_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D0D RID: 3341 RVA: 0x00043450 File Offset: 0x00041650
		[CallerCount(0)]
		public unsafe virtual void InitTrackCount()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RegexRunner.NativeMethodInfoPtr_InitTrackCount_Protected_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D0E RID: 3342 RVA: 0x000434A0 File Offset: 0x000416A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 577180, RefRangeEnd = 577181, XrefRangeStart = 577159, XrefRangeEnd = 577180, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitMatch()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexRunner.NativeMethodInfoPtr_InitMatch_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D0F RID: 3343 RVA: 0x000434E4 File Offset: 0x000416E4
		[CallerCount(0)]
		public unsafe Match TidyMatch(bool quick)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref quick;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexRunner.NativeMethodInfoPtr_TidyMatch_Private_Match_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Match>(intPtr3) : null;
			}
		}

		// Token: 0x06000D10 RID: 3344 RVA: 0x0004354C File Offset: 0x0004174C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 577191, RefRangeEnd = 577194, XrefRangeStart = 577181, XrefRangeEnd = 577191, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnsureStorage()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexRunner.NativeMethodInfoPtr_EnsureStorage_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D11 RID: 3345 RVA: 0x00043590 File Offset: 0x00041790
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 577205, RefRangeEnd = 577207, XrefRangeStart = 577194, XrefRangeEnd = 577205, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsBoundary(int index, int startpos, int endpos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startpos;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref endpos;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexRunner.NativeMethodInfoPtr_IsBoundary_Protected_Boolean_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D12 RID: 3346 RVA: 0x00043618 File Offset: 0x00041818
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 577218, RefRangeEnd = 577220, XrefRangeStart = 577207, XrefRangeEnd = 577218, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsECMABoundary(int index, int startpos, int endpos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startpos;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref endpos;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexRunner.NativeMethodInfoPtr_IsECMABoundary_Protected_Boolean_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D13 RID: 3347 RVA: 0x000436A0 File Offset: 0x000418A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 577220, XrefRangeEnd = 577226, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DoubleTrack()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexRunner.NativeMethodInfoPtr_DoubleTrack_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D14 RID: 3348 RVA: 0x000436E4 File Offset: 0x000418E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 577226, XrefRangeEnd = 577232, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DoubleStack()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexRunner.NativeMethodInfoPtr_DoubleStack_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D15 RID: 3349 RVA: 0x00043728 File Offset: 0x00041928
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 577232, XrefRangeEnd = 577238, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DoubleCrawl()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexRunner.NativeMethodInfoPtr_DoubleCrawl_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D16 RID: 3350 RVA: 0x0004376C File Offset: 0x0004196C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 577243, RefRangeEnd = 577246, XrefRangeStart = 577238, XrefRangeEnd = 577243, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Crawl(int i)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexRunner.NativeMethodInfoPtr_Crawl_Protected_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D17 RID: 3351 RVA: 0x000437C0 File Offset: 0x000419C0
		[CallerCount(0)]
		public unsafe int Popcrawl()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexRunner.NativeMethodInfoPtr_Popcrawl_Protected_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D18 RID: 3352 RVA: 0x00043810 File Offset: 0x00041A10
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 577246, RefRangeEnd = 577249, XrefRangeStart = 577246, XrefRangeEnd = 577246, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Crawlpos()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexRunner.NativeMethodInfoPtr_Crawlpos_Protected_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D19 RID: 3353 RVA: 0x00043860 File Offset: 0x00041A60
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 577251, RefRangeEnd = 577252, XrefRangeStart = 577249, XrefRangeEnd = 577251, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Capture(int capnum, int start, int end)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref capnum;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref end;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexRunner.NativeMethodInfoPtr_Capture_Protected_Void_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D1A RID: 3354 RVA: 0x000438DC File Offset: 0x00041ADC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 577255, RefRangeEnd = 577256, XrefRangeStart = 577252, XrefRangeEnd = 577255, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TransferCapture(int capnum, int uncapnum, int start, int end)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref capnum;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref uncapnum;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref end;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexRunner.NativeMethodInfoPtr_TransferCapture_Protected_Void_Int32_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D1B RID: 3355 RVA: 0x0004396C File Offset: 0x00041B6C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 577258, RefRangeEnd = 577262, XrefRangeStart = 577256, XrefRangeEnd = 577258, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Uncapture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexRunner.NativeMethodInfoPtr_Uncapture_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D1C RID: 3356 RVA: 0x000439B0 File Offset: 0x00041BB0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 577263, RefRangeEnd = 577266, XrefRangeStart = 577262, XrefRangeEnd = 577263, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsMatched(int cap)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cap;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexRunner.NativeMethodInfoPtr_IsMatched_Protected_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D1D RID: 3357 RVA: 0x00043A14 File Offset: 0x00041C14
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 577267, RefRangeEnd = 577268, XrefRangeStart = 577266, XrefRangeEnd = 577267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int MatchIndex(int cap)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cap;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexRunner.NativeMethodInfoPtr_MatchIndex_Protected_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D1E RID: 3358 RVA: 0x00043A78 File Offset: 0x00041C78
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 577269, RefRangeEnd = 577270, XrefRangeStart = 577268, XrefRangeEnd = 577269, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int MatchLength(int cap)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cap;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexRunner.NativeMethodInfoPtr_MatchLength_Protected_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D1F RID: 3359 RVA: 0x00043ADC File Offset: 0x00041CDC
		// Note: this type is marked as 'beforefieldinit'.
		static RegexRunner()
		{
			Il2CppClassPointerStore<RegexRunner>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Text.RegularExpressions", "RegexRunner");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RegexRunner>.NativeClassPtr);
			RegexRunner.NativeFieldInfoPtr_runtextbeg = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexRunner>.NativeClassPtr, "runtextbeg");
			RegexRunner.NativeFieldInfoPtr_runtextend = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexRunner>.NativeClassPtr, "runtextend");
			RegexRunner.NativeFieldInfoPtr_runtextstart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexRunner>.NativeClassPtr, "runtextstart");
			RegexRunner.NativeFieldInfoPtr_runtext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexRunner>.NativeClassPtr, "runtext");
			RegexRunner.NativeFieldInfoPtr_runtextpos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexRunner>.NativeClassPtr, "runtextpos");
			RegexRunner.NativeFieldInfoPtr_runtrack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexRunner>.NativeClassPtr, "runtrack");
			RegexRunner.NativeFieldInfoPtr_runtrackpos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexRunner>.NativeClassPtr, "runtrackpos");
			RegexRunner.NativeFieldInfoPtr_runstack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexRunner>.NativeClassPtr, "runstack");
			RegexRunner.NativeFieldInfoPtr_runstackpos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexRunner>.NativeClassPtr, "runstackpos");
			RegexRunner.NativeFieldInfoPtr_runcrawl = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexRunner>.NativeClassPtr, "runcrawl");
			RegexRunner.NativeFieldInfoPtr_runcrawlpos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexRunner>.NativeClassPtr, "runcrawlpos");
			RegexRunner.NativeFieldInfoPtr_runtrackcount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexRunner>.NativeClassPtr, "runtrackcount");
			RegexRunner.NativeFieldInfoPtr_runmatch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexRunner>.NativeClassPtr, "runmatch");
			RegexRunner.NativeFieldInfoPtr_runregex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexRunner>.NativeClassPtr, "runregex");
			RegexRunner.NativeFieldInfoPtr__timeout = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexRunner>.NativeClassPtr, "_timeout");
			RegexRunner.NativeFieldInfoPtr__ignoreTimeout = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexRunner>.NativeClassPtr, "_ignoreTimeout");
			RegexRunner.NativeFieldInfoPtr__timeoutOccursAt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexRunner>.NativeClassPtr, "_timeoutOccursAt");
			RegexRunner.NativeFieldInfoPtr_TimeoutCheckFrequency = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexRunner>.NativeClassPtr, "TimeoutCheckFrequency");
			RegexRunner.NativeFieldInfoPtr__timeoutChecksToSkip = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexRunner>.NativeClassPtr, "_timeoutChecksToSkip");
			RegexRunner.NativeMethodInfoPtr__ctor_FamOrAssem_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexRunner>.NativeClassPtr, 100664870);
			RegexRunner.NativeMethodInfoPtr_Scan_FamOrAssem_Match_Regex_String_Int32_Int32_Int32_Int32_Boolean_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexRunner>.NativeClassPtr, 100664871);
			RegexRunner.NativeMethodInfoPtr_StartTimeoutWatch_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexRunner>.NativeClassPtr, 100664872);
			RegexRunner.NativeMethodInfoPtr_CheckTimeout_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexRunner>.NativeClassPtr, 100664873);
			RegexRunner.NativeMethodInfoPtr_DoCheckTimeout_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexRunner>.NativeClassPtr, 100664874);
			RegexRunner.NativeMethodInfoPtr_Go_Protected_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexRunner>.NativeClassPtr, 100664875);
			RegexRunner.NativeMethodInfoPtr_FindFirstChar_Protected_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexRunner>.NativeClassPtr, 100664876);
			RegexRunner.NativeMethodInfoPtr_InitTrackCount_Protected_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexRunner>.NativeClassPtr, 100664877);
			RegexRunner.NativeMethodInfoPtr_InitMatch_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexRunner>.NativeClassPtr, 100664878);
			RegexRunner.NativeMethodInfoPtr_TidyMatch_Private_Match_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexRunner>.NativeClassPtr, 100664879);
			RegexRunner.NativeMethodInfoPtr_EnsureStorage_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexRunner>.NativeClassPtr, 100664880);
			RegexRunner.NativeMethodInfoPtr_IsBoundary_Protected_Boolean_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexRunner>.NativeClassPtr, 100664881);
			RegexRunner.NativeMethodInfoPtr_IsECMABoundary_Protected_Boolean_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexRunner>.NativeClassPtr, 100664882);
			RegexRunner.NativeMethodInfoPtr_DoubleTrack_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexRunner>.NativeClassPtr, 100664883);
			RegexRunner.NativeMethodInfoPtr_DoubleStack_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexRunner>.NativeClassPtr, 100664884);
			RegexRunner.NativeMethodInfoPtr_DoubleCrawl_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexRunner>.NativeClassPtr, 100664885);
			RegexRunner.NativeMethodInfoPtr_Crawl_Protected_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexRunner>.NativeClassPtr, 100664886);
			RegexRunner.NativeMethodInfoPtr_Popcrawl_Protected_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexRunner>.NativeClassPtr, 100664887);
			RegexRunner.NativeMethodInfoPtr_Crawlpos_Protected_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexRunner>.NativeClassPtr, 100664888);
			RegexRunner.NativeMethodInfoPtr_Capture_Protected_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexRunner>.NativeClassPtr, 100664889);
			RegexRunner.NativeMethodInfoPtr_TransferCapture_Protected_Void_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexRunner>.NativeClassPtr, 100664890);
			RegexRunner.NativeMethodInfoPtr_Uncapture_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexRunner>.NativeClassPtr, 100664891);
			RegexRunner.NativeMethodInfoPtr_IsMatched_Protected_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexRunner>.NativeClassPtr, 100664892);
			RegexRunner.NativeMethodInfoPtr_MatchIndex_Protected_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexRunner>.NativeClassPtr, 100664893);
			RegexRunner.NativeMethodInfoPtr_MatchLength_Protected_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexRunner>.NativeClassPtr, 100664894);
		}

		// Token: 0x06000D20 RID: 3360 RVA: 0x0000257C File Offset: 0x0000077C
		public RegexRunner(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700037F RID: 895
		// (get) Token: 0x06000D21 RID: 3361 RVA: 0x00043E7C File Offset: 0x0004207C
		// (set) Token: 0x06000D22 RID: 3362 RVA: 0x00043EA4 File Offset: 0x000420A4
		public unsafe int runtextbeg
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexRunner.NativeFieldInfoPtr_runtextbeg);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexRunner.NativeFieldInfoPtr_runtextbeg)) = value;
			}
		}

		// Token: 0x17000380 RID: 896
		// (get) Token: 0x06000D23 RID: 3363 RVA: 0x00043EC8 File Offset: 0x000420C8
		// (set) Token: 0x06000D24 RID: 3364 RVA: 0x00043EF0 File Offset: 0x000420F0
		public unsafe int runtextend
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexRunner.NativeFieldInfoPtr_runtextend);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexRunner.NativeFieldInfoPtr_runtextend)) = value;
			}
		}

		// Token: 0x17000381 RID: 897
		// (get) Token: 0x06000D25 RID: 3365 RVA: 0x00043F14 File Offset: 0x00042114
		// (set) Token: 0x06000D26 RID: 3366 RVA: 0x00043F3C File Offset: 0x0004213C
		public unsafe int runtextstart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexRunner.NativeFieldInfoPtr_runtextstart);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexRunner.NativeFieldInfoPtr_runtextstart)) = value;
			}
		}

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x06000D27 RID: 3367 RVA: 0x00043F60 File Offset: 0x00042160
		// (set) Token: 0x06000D28 RID: 3368 RVA: 0x00043F89 File Offset: 0x00042189
		public unsafe string runtext
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexRunner.NativeFieldInfoPtr_runtext);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexRunner.NativeFieldInfoPtr_runtext), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000383 RID: 899
		// (get) Token: 0x06000D29 RID: 3369 RVA: 0x00043FB0 File Offset: 0x000421B0
		// (set) Token: 0x06000D2A RID: 3370 RVA: 0x00043FD8 File Offset: 0x000421D8
		public unsafe int runtextpos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexRunner.NativeFieldInfoPtr_runtextpos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexRunner.NativeFieldInfoPtr_runtextpos)) = value;
			}
		}

		// Token: 0x17000384 RID: 900
		// (get) Token: 0x06000D2B RID: 3371 RVA: 0x00043FFC File Offset: 0x000421FC
		// (set) Token: 0x06000D2C RID: 3372 RVA: 0x00044030 File Offset: 0x00042230
		public unsafe Il2CppStructArray<int> runtrack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexRunner.NativeFieldInfoPtr_runtrack);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexRunner.NativeFieldInfoPtr_runtrack), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x06000D2D RID: 3373 RVA: 0x00044058 File Offset: 0x00042258
		// (set) Token: 0x06000D2E RID: 3374 RVA: 0x00044080 File Offset: 0x00042280
		public unsafe int runtrackpos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexRunner.NativeFieldInfoPtr_runtrackpos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexRunner.NativeFieldInfoPtr_runtrackpos)) = value;
			}
		}

		// Token: 0x17000386 RID: 902
		// (get) Token: 0x06000D2F RID: 3375 RVA: 0x000440A4 File Offset: 0x000422A4
		// (set) Token: 0x06000D30 RID: 3376 RVA: 0x000440D8 File Offset: 0x000422D8
		public unsafe Il2CppStructArray<int> runstack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexRunner.NativeFieldInfoPtr_runstack);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexRunner.NativeFieldInfoPtr_runstack), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x06000D31 RID: 3377 RVA: 0x00044100 File Offset: 0x00042300
		// (set) Token: 0x06000D32 RID: 3378 RVA: 0x00044128 File Offset: 0x00042328
		public unsafe int runstackpos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexRunner.NativeFieldInfoPtr_runstackpos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexRunner.NativeFieldInfoPtr_runstackpos)) = value;
			}
		}

		// Token: 0x17000388 RID: 904
		// (get) Token: 0x06000D33 RID: 3379 RVA: 0x0004414C File Offset: 0x0004234C
		// (set) Token: 0x06000D34 RID: 3380 RVA: 0x00044180 File Offset: 0x00042380
		public unsafe Il2CppStructArray<int> runcrawl
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexRunner.NativeFieldInfoPtr_runcrawl);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexRunner.NativeFieldInfoPtr_runcrawl), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000389 RID: 905
		// (get) Token: 0x06000D35 RID: 3381 RVA: 0x000441A8 File Offset: 0x000423A8
		// (set) Token: 0x06000D36 RID: 3382 RVA: 0x000441D0 File Offset: 0x000423D0
		public unsafe int runcrawlpos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexRunner.NativeFieldInfoPtr_runcrawlpos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexRunner.NativeFieldInfoPtr_runcrawlpos)) = value;
			}
		}

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x06000D37 RID: 3383 RVA: 0x000441F4 File Offset: 0x000423F4
		// (set) Token: 0x06000D38 RID: 3384 RVA: 0x0004421C File Offset: 0x0004241C
		public unsafe int runtrackcount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexRunner.NativeFieldInfoPtr_runtrackcount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexRunner.NativeFieldInfoPtr_runtrackcount)) = value;
			}
		}

		// Token: 0x1700038B RID: 907
		// (get) Token: 0x06000D39 RID: 3385 RVA: 0x00044240 File Offset: 0x00042440
		// (set) Token: 0x06000D3A RID: 3386 RVA: 0x00044274 File Offset: 0x00042474
		public unsafe Match runmatch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexRunner.NativeFieldInfoPtr_runmatch);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Match>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexRunner.NativeFieldInfoPtr_runmatch), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700038C RID: 908
		// (get) Token: 0x06000D3B RID: 3387 RVA: 0x0004429C File Offset: 0x0004249C
		// (set) Token: 0x06000D3C RID: 3388 RVA: 0x000442D0 File Offset: 0x000424D0
		public unsafe Regex runregex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexRunner.NativeFieldInfoPtr_runregex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Regex>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexRunner.NativeFieldInfoPtr_runregex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700038D RID: 909
		// (get) Token: 0x06000D3D RID: 3389 RVA: 0x000442F8 File Offset: 0x000424F8
		// (set) Token: 0x06000D3E RID: 3390 RVA: 0x00044320 File Offset: 0x00042520
		public unsafe int _timeout
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexRunner.NativeFieldInfoPtr__timeout);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexRunner.NativeFieldInfoPtr__timeout)) = value;
			}
		}

		// Token: 0x1700038E RID: 910
		// (get) Token: 0x06000D3F RID: 3391 RVA: 0x00044344 File Offset: 0x00042544
		// (set) Token: 0x06000D40 RID: 3392 RVA: 0x0004436C File Offset: 0x0004256C
		public unsafe bool _ignoreTimeout
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexRunner.NativeFieldInfoPtr__ignoreTimeout);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexRunner.NativeFieldInfoPtr__ignoreTimeout)) = value;
			}
		}

		// Token: 0x1700038F RID: 911
		// (get) Token: 0x06000D41 RID: 3393 RVA: 0x00044390 File Offset: 0x00042590
		// (set) Token: 0x06000D42 RID: 3394 RVA: 0x000443B8 File Offset: 0x000425B8
		public unsafe int _timeoutOccursAt
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexRunner.NativeFieldInfoPtr__timeoutOccursAt);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexRunner.NativeFieldInfoPtr__timeoutOccursAt)) = value;
			}
		}

		// Token: 0x17000390 RID: 912
		// (get) Token: 0x06000D43 RID: 3395 RVA: 0x000443DC File Offset: 0x000425DC
		// (set) Token: 0x06000D44 RID: 3396 RVA: 0x000443FA File Offset: 0x000425FA
		public unsafe static int TimeoutCheckFrequency
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RegexRunner.NativeFieldInfoPtr_TimeoutCheckFrequency, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexRunner.NativeFieldInfoPtr_TimeoutCheckFrequency, (void*)(&value));
			}
		}

		// Token: 0x17000391 RID: 913
		// (get) Token: 0x06000D45 RID: 3397 RVA: 0x0004440C File Offset: 0x0004260C
		// (set) Token: 0x06000D46 RID: 3398 RVA: 0x00044434 File Offset: 0x00042634
		public unsafe int _timeoutChecksToSkip
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexRunner.NativeFieldInfoPtr__timeoutChecksToSkip);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexRunner.NativeFieldInfoPtr__timeoutChecksToSkip)) = value;
			}
		}

		// Token: 0x04000A35 RID: 2613
		private static readonly IntPtr NativeFieldInfoPtr_runtextbeg;

		// Token: 0x04000A36 RID: 2614
		private static readonly IntPtr NativeFieldInfoPtr_runtextend;

		// Token: 0x04000A37 RID: 2615
		private static readonly IntPtr NativeFieldInfoPtr_runtextstart;

		// Token: 0x04000A38 RID: 2616
		private static readonly IntPtr NativeFieldInfoPtr_runtext;

		// Token: 0x04000A39 RID: 2617
		private static readonly IntPtr NativeFieldInfoPtr_runtextpos;

		// Token: 0x04000A3A RID: 2618
		private static readonly IntPtr NativeFieldInfoPtr_runtrack;

		// Token: 0x04000A3B RID: 2619
		private static readonly IntPtr NativeFieldInfoPtr_runtrackpos;

		// Token: 0x04000A3C RID: 2620
		private static readonly IntPtr NativeFieldInfoPtr_runstack;

		// Token: 0x04000A3D RID: 2621
		private static readonly IntPtr NativeFieldInfoPtr_runstackpos;

		// Token: 0x04000A3E RID: 2622
		private static readonly IntPtr NativeFieldInfoPtr_runcrawl;

		// Token: 0x04000A3F RID: 2623
		private static readonly IntPtr NativeFieldInfoPtr_runcrawlpos;

		// Token: 0x04000A40 RID: 2624
		private static readonly IntPtr NativeFieldInfoPtr_runtrackcount;

		// Token: 0x04000A41 RID: 2625
		private static readonly IntPtr NativeFieldInfoPtr_runmatch;

		// Token: 0x04000A42 RID: 2626
		private static readonly IntPtr NativeFieldInfoPtr_runregex;

		// Token: 0x04000A43 RID: 2627
		private static readonly IntPtr NativeFieldInfoPtr__timeout;

		// Token: 0x04000A44 RID: 2628
		private static readonly IntPtr NativeFieldInfoPtr__ignoreTimeout;

		// Token: 0x04000A45 RID: 2629
		private static readonly IntPtr NativeFieldInfoPtr__timeoutOccursAt;

		// Token: 0x04000A46 RID: 2630
		private static readonly IntPtr NativeFieldInfoPtr_TimeoutCheckFrequency;

		// Token: 0x04000A47 RID: 2631
		private static readonly IntPtr NativeFieldInfoPtr__timeoutChecksToSkip;

		// Token: 0x04000A48 RID: 2632
		private static readonly IntPtr NativeMethodInfoPtr__ctor_FamOrAssem_Void_0;

		// Token: 0x04000A49 RID: 2633
		private static readonly IntPtr NativeMethodInfoPtr_Scan_FamOrAssem_Match_Regex_String_Int32_Int32_Int32_Int32_Boolean_TimeSpan_0;

		// Token: 0x04000A4A RID: 2634
		private static readonly IntPtr NativeMethodInfoPtr_StartTimeoutWatch_Private_Void_0;

		// Token: 0x04000A4B RID: 2635
		private static readonly IntPtr NativeMethodInfoPtr_CheckTimeout_Protected_Void_0;

		// Token: 0x04000A4C RID: 2636
		private static readonly IntPtr NativeMethodInfoPtr_DoCheckTimeout_Private_Void_0;

		// Token: 0x04000A4D RID: 2637
		private static readonly IntPtr NativeMethodInfoPtr_Go_Protected_Abstract_Virtual_New_Void_0;

		// Token: 0x04000A4E RID: 2638
		private static readonly IntPtr NativeMethodInfoPtr_FindFirstChar_Protected_Abstract_Virtual_New_Boolean_0;

		// Token: 0x04000A4F RID: 2639
		private static readonly IntPtr NativeMethodInfoPtr_InitTrackCount_Protected_Abstract_Virtual_New_Void_0;

		// Token: 0x04000A50 RID: 2640
		private static readonly IntPtr NativeMethodInfoPtr_InitMatch_Private_Void_0;

		// Token: 0x04000A51 RID: 2641
		private static readonly IntPtr NativeMethodInfoPtr_TidyMatch_Private_Match_Boolean_0;

		// Token: 0x04000A52 RID: 2642
		private static readonly IntPtr NativeMethodInfoPtr_EnsureStorage_Protected_Void_0;

		// Token: 0x04000A53 RID: 2643
		private static readonly IntPtr NativeMethodInfoPtr_IsBoundary_Protected_Boolean_Int32_Int32_Int32_0;

		// Token: 0x04000A54 RID: 2644
		private static readonly IntPtr NativeMethodInfoPtr_IsECMABoundary_Protected_Boolean_Int32_Int32_Int32_0;

		// Token: 0x04000A55 RID: 2645
		private static readonly IntPtr NativeMethodInfoPtr_DoubleTrack_Protected_Void_0;

		// Token: 0x04000A56 RID: 2646
		private static readonly IntPtr NativeMethodInfoPtr_DoubleStack_Protected_Void_0;

		// Token: 0x04000A57 RID: 2647
		private static readonly IntPtr NativeMethodInfoPtr_DoubleCrawl_Protected_Void_0;

		// Token: 0x04000A58 RID: 2648
		private static readonly IntPtr NativeMethodInfoPtr_Crawl_Protected_Void_Int32_0;

		// Token: 0x04000A59 RID: 2649
		private static readonly IntPtr NativeMethodInfoPtr_Popcrawl_Protected_Int32_0;

		// Token: 0x04000A5A RID: 2650
		private static readonly IntPtr NativeMethodInfoPtr_Crawlpos_Protected_Int32_0;

		// Token: 0x04000A5B RID: 2651
		private static readonly IntPtr NativeMethodInfoPtr_Capture_Protected_Void_Int32_Int32_Int32_0;

		// Token: 0x04000A5C RID: 2652
		private static readonly IntPtr NativeMethodInfoPtr_TransferCapture_Protected_Void_Int32_Int32_Int32_Int32_0;

		// Token: 0x04000A5D RID: 2653
		private static readonly IntPtr NativeMethodInfoPtr_Uncapture_Protected_Void_0;

		// Token: 0x04000A5E RID: 2654
		private static readonly IntPtr NativeMethodInfoPtr_IsMatched_Protected_Boolean_Int32_0;

		// Token: 0x04000A5F RID: 2655
		private static readonly IntPtr NativeMethodInfoPtr_MatchIndex_Protected_Int32_Int32_0;

		// Token: 0x04000A60 RID: 2656
		private static readonly IntPtr NativeMethodInfoPtr_MatchLength_Protected_Int32_Int32_0;
	}
}
