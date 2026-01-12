using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Threading;
using Il2CppSystem.Threading.Tasks;
using Parse.Core.Internal;

namespace Parse.Analytics.Internal
{
	// Token: 0x02000165 RID: 357
	public class ParseAnalyticsController : Object
	{
		// Token: 0x17000380 RID: 896
		// (get) Token: 0x06000D6A RID: 3434 RVA: 0x00046C0C File Offset: 0x00044E0C
		public unsafe IParseCommandRunner Runner
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseAnalyticsController.NativeMethodInfoPtr_get_Runner_Private_get_IParseCommandRunner_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IParseCommandRunner>(intPtr3) : null;
			}
		}

		// Token: 0x06000D6B RID: 3435 RVA: 0x00046C64 File Offset: 0x00044E64
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseAnalyticsController(IParseCommandRunner commandRunner)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseAnalyticsController>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(commandRunner);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseAnalyticsController.NativeMethodInfoPtr__ctor_Public_Void_IParseCommandRunner_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D6C RID: 3436 RVA: 0x00046CC8 File Offset: 0x00044EC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1029327, XrefRangeEnd = 1029375, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task TrackEventAsync(string name, IDictionary<string, string> dimensions, string sessionToken, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dimensions);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(sessionToken);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseAnalyticsController.NativeMethodInfoPtr_TrackEventAsync_Public_Virtual_Final_New_Task_String_IDictionary_2_String_String_String_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06000D6D RID: 3437 RVA: 0x00046D84 File Offset: 0x00044F84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1029375, XrefRangeEnd = 1029418, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task TrackAppOpenedAsync(string pushHash, string sessionToken, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(pushHash);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(sessionToken);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseAnalyticsController.NativeMethodInfoPtr_TrackAppOpenedAsync_Public_Virtual_Final_New_Task_String_String_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06000D6E RID: 3438 RVA: 0x00046E28 File Offset: 0x00045028
		// Note: this type is marked as 'beforefieldinit'.
		static ParseAnalyticsController()
		{
			Il2CppClassPointerStore<ParseAnalyticsController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Analytics.Internal", "ParseAnalyticsController");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseAnalyticsController>.NativeClassPtr);
			ParseAnalyticsController.NativeFieldInfoPtr_field_Private_IParseCommandRunner_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseAnalyticsController>.NativeClassPtr, "<Runner>k__BackingField");
			ParseAnalyticsController.NativeMethodInfoPtr_get_Runner_Private_get_IParseCommandRunner_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseAnalyticsController>.NativeClassPtr, 100664929);
			ParseAnalyticsController.NativeMethodInfoPtr__ctor_Public_Void_IParseCommandRunner_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseAnalyticsController>.NativeClassPtr, 100664930);
			ParseAnalyticsController.NativeMethodInfoPtr_TrackEventAsync_Public_Virtual_Final_New_Task_String_IDictionary_2_String_String_String_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseAnalyticsController>.NativeClassPtr, 100664931);
			ParseAnalyticsController.NativeMethodInfoPtr_TrackAppOpenedAsync_Public_Virtual_Final_New_Task_String_String_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseAnalyticsController>.NativeClassPtr, 100664932);
		}

		// Token: 0x06000D6F RID: 3439 RVA: 0x00002409 File Offset: 0x00000609
		public ParseAnalyticsController(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700037F RID: 895
		// (get) Token: 0x06000D70 RID: 3440 RVA: 0x00046EBC File Offset: 0x000450BC
		// (set) Token: 0x06000D71 RID: 3441 RVA: 0x00046EF0 File Offset: 0x000450F0
		public unsafe IParseCommandRunner field_Private_IParseCommandRunner_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseAnalyticsController.NativeFieldInfoPtr_field_Private_IParseCommandRunner_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IParseCommandRunner>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseAnalyticsController.NativeFieldInfoPtr_field_Private_IParseCommandRunner_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400090F RID: 2319
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IParseCommandRunner_0;

		// Token: 0x04000910 RID: 2320
		private static readonly IntPtr NativeMethodInfoPtr_get_Runner_Private_get_IParseCommandRunner_0;

		// Token: 0x04000911 RID: 2321
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IParseCommandRunner_0;

		// Token: 0x04000912 RID: 2322
		private static readonly IntPtr NativeMethodInfoPtr_TrackEventAsync_Public_Virtual_Final_New_Task_String_IDictionary_2_String_String_String_CancellationToken_0;

		// Token: 0x04000913 RID: 2323
		private static readonly IntPtr NativeMethodInfoPtr_TrackAppOpenedAsync_Public_Virtual_Final_New_Task_String_String_CancellationToken_0;
	}
}
