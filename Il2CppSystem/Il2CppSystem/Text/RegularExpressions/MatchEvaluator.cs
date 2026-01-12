using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Text.RegularExpressions
{
	// Token: 0x020000E9 RID: 233
	public sealed class MatchEvaluator : MulticastDelegate
	{
		// Token: 0x06000AE4 RID: 2788 RVA: 0x000395B4 File Offset: 0x000377B4
		[CallerCount(294)]
		[CachedScanResults(RefRangeStart = 571959, RefRangeEnd = 572253, XrefRangeStart = 571947, XrefRangeEnd = 571959, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MatchEvaluator(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MatchEvaluator>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MatchEvaluator.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AE5 RID: 2789 RVA: 0x0003962C File Offset: 0x0003782C
		[CallerCount(0)]
		public unsafe string Invoke(Match match)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(match);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MatchEvaluator.NativeMethodInfoPtr_Invoke_Public_Virtual_New_String_Match_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000AE6 RID: 2790 RVA: 0x00039690 File Offset: 0x00037890
		// Note: this type is marked as 'beforefieldinit'.
		static MatchEvaluator()
		{
			Il2CppClassPointerStore<MatchEvaluator>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Text.RegularExpressions", "MatchEvaluator");
			MatchEvaluator.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MatchEvaluator>.NativeClassPtr, 100664639);
			MatchEvaluator.NativeMethodInfoPtr_Invoke_Public_Virtual_New_String_Match_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MatchEvaluator>.NativeClassPtr, 100664640);
		}

		// Token: 0x06000AE7 RID: 2791 RVA: 0x00003A93 File Offset: 0x00001C93
		public MatchEvaluator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000AE8 RID: 2792 RVA: 0x000396DE File Offset: 0x000378DE
		public static implicit operator MatchEvaluator(Func<Match, string> A_0)
		{
			return DelegateSupport.ConvertDelegate<MatchEvaluator>(A_0);
		}

		// Token: 0x06000AE9 RID: 2793 RVA: 0x000396E6 File Offset: 0x000378E6
		public static MatchEvaluator operator +(MatchEvaluator A_0, MatchEvaluator A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<MatchEvaluator>();
		}

		// Token: 0x06000AEA RID: 2794 RVA: 0x000396F4 File Offset: 0x000378F4
		public static MatchEvaluator operator -(MatchEvaluator A_0, MatchEvaluator A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<MatchEvaluator>();
			}
			return delegate2;
		}

		// Token: 0x040008AD RID: 2221
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x040008AE RID: 2222
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_String_Match_0;
	}
}
