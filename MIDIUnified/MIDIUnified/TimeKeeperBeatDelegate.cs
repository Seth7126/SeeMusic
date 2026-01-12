using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

// Token: 0x02000052 RID: 82
public sealed class TimeKeeperBeatDelegate : MulticastDelegate
{
	// Token: 0x060008CA RID: 2250 RVA: 0x00028E90 File Offset: 0x00027090
	[CallerCount(21)]
	[CachedScanResults(RefRangeStart = 442615, RefRangeEnd = 442636, XrefRangeStart = 442615, XrefRangeEnd = 442636, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe TimeKeeperBeatDelegate(Object @object, IntPtr method)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimeKeeperBeatDelegate>.NativeClassPtr))
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeKeeperBeatDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060008CB RID: 2251 RVA: 0x00028F08 File Offset: 0x00027108
	[CallerCount(0)]
	public unsafe void Invoke(int beat, int beatNumerator, int beatDenominator)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref beat;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref beatNumerator;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref beatDenominator;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeKeeperBeatDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060008CC RID: 2252 RVA: 0x00028F84 File Offset: 0x00027184
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947707, XrefRangeEnd = 947715, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IAsyncResult BeginInvoke(int beat, int beatNumerator, int beatDenominator, AsyncCallback callback, Object @object)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref beat;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref beatNumerator;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref beatDenominator;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeKeeperBeatDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Int32_Int32_Int32_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
	}

	// Token: 0x060008CD RID: 2253 RVA: 0x00029044 File Offset: 0x00027244
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void EndInvoke(IAsyncResult result)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeKeeperBeatDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060008CE RID: 2254 RVA: 0x000290A0 File Offset: 0x000272A0
	// Note: this type is marked as 'beforefieldinit'.
	static TimeKeeperBeatDelegate()
	{
		Il2CppClassPointerStore<TimeKeeperBeatDelegate>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "", "TimeKeeperBeatDelegate");
		TimeKeeperBeatDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeKeeperBeatDelegate>.NativeClassPtr, 100664221);
		TimeKeeperBeatDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeKeeperBeatDelegate>.NativeClassPtr, 100664222);
		TimeKeeperBeatDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Int32_Int32_Int32_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeKeeperBeatDelegate>.NativeClassPtr, 100664223);
		TimeKeeperBeatDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeKeeperBeatDelegate>.NativeClassPtr, 100664224);
	}

	// Token: 0x060008CF RID: 2255 RVA: 0x0000B9DD File Offset: 0x00009BDD
	public TimeKeeperBeatDelegate(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x060008D0 RID: 2256 RVA: 0x00029116 File Offset: 0x00027316
	public static implicit operator TimeKeeperBeatDelegate(Action<int, int, int> A_0)
	{
		return DelegateSupport.ConvertDelegate<TimeKeeperBeatDelegate>(A_0);
	}

	// Token: 0x060008D1 RID: 2257 RVA: 0x0002911E File Offset: 0x0002731E
	public static TimeKeeperBeatDelegate operator +(TimeKeeperBeatDelegate A_0, TimeKeeperBeatDelegate A_1)
	{
		return Delegate.Combine(A_0, A_1).Cast<TimeKeeperBeatDelegate>();
	}

	// Token: 0x060008D2 RID: 2258 RVA: 0x0002912C File Offset: 0x0002732C
	public static TimeKeeperBeatDelegate operator -(TimeKeeperBeatDelegate A_0, TimeKeeperBeatDelegate A_1)
	{
		Delegate delegate2;
		Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
		if (@delegate != null)
		{
			delegate2 = @delegate.Cast<TimeKeeperBeatDelegate>();
		}
		return delegate2;
	}

	// Token: 0x04000617 RID: 1559
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

	// Token: 0x04000618 RID: 1560
	private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Int32_Int32_Int32_0;

	// Token: 0x04000619 RID: 1561
	private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Int32_Int32_Int32_AsyncCallback_Object_0;

	// Token: 0x0400061A RID: 1562
	private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
}
