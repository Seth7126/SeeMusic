using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Net
{
	// Token: 0x020001B4 RID: 436
	public sealed class HeaderParser : MulticastDelegate
	{
		// Token: 0x06001910 RID: 6416 RVA: 0x000813C8 File Offset: 0x0007F5C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HeaderParser(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HeaderParser>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HeaderParser.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001911 RID: 6417 RVA: 0x00081440 File Offset: 0x0007F640
		[CallerCount(0)]
		public unsafe Il2CppStringArray Invoke(string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HeaderParser.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Il2CppStringArray_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x06001912 RID: 6418 RVA: 0x000814B0 File Offset: 0x0007F6B0
		// Note: this type is marked as 'beforefieldinit'.
		static HeaderParser()
		{
			Il2CppClassPointerStore<HeaderParser>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "HeaderParser");
			HeaderParser.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HeaderParser>.NativeClassPtr, 100666538);
			HeaderParser.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Il2CppStringArray_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HeaderParser>.NativeClassPtr, 100666539);
		}

		// Token: 0x06001913 RID: 6419 RVA: 0x00003A93 File Offset: 0x00001C93
		public HeaderParser(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06001914 RID: 6420 RVA: 0x000814FE File Offset: 0x0007F6FE
		public static implicit operator HeaderParser(Func<string, Il2CppStringArray> A_0)
		{
			return DelegateSupport.ConvertDelegate<HeaderParser>(A_0);
		}

		// Token: 0x06001915 RID: 6421 RVA: 0x00081506 File Offset: 0x0007F706
		public static HeaderParser operator +(HeaderParser A_0, HeaderParser A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<HeaderParser>();
		}

		// Token: 0x06001916 RID: 6422 RVA: 0x00081514 File Offset: 0x0007F714
		public static HeaderParser operator -(HeaderParser A_0, HeaderParser A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<HeaderParser>();
			}
			return delegate2;
		}

		// Token: 0x040014D5 RID: 5333
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x040014D6 RID: 5334
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Il2CppStringArray_String_0;
	}
}
