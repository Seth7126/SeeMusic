using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Data
{
	// Token: 0x02000073 RID: 115
	public sealed class MergeFailedEventHandler : MulticastDelegate
	{
		// Token: 0x060009DF RID: 2527 RVA: 0x0003A9D4 File Offset: 0x00038BD4
		[CallerCount(77)]
		[CachedScanResults(RefRangeStart = 20747, RefRangeEnd = 20824, XrefRangeStart = 20747, XrefRangeEnd = 20824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MergeFailedEventHandler(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MergeFailedEventHandler>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MergeFailedEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009E0 RID: 2528 RVA: 0x0003AA4C File Offset: 0x00038C4C
		[CallerCount(0)]
		public unsafe void Invoke(Object sender, MergeFailedEventArgs e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sender);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(e);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MergeFailedEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_MergeFailedEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009E1 RID: 2529 RVA: 0x0003AAC0 File Offset: 0x00038CC0
		// Note: this type is marked as 'beforefieldinit'.
		static MergeFailedEventHandler()
		{
			Il2CppClassPointerStore<MergeFailedEventHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "MergeFailedEventHandler");
			MergeFailedEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MergeFailedEventHandler>.NativeClassPtr, 100664855);
			MergeFailedEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_MergeFailedEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MergeFailedEventHandler>.NativeClassPtr, 100664856);
		}

		// Token: 0x060009E2 RID: 2530 RVA: 0x0000C312 File Offset: 0x0000A512
		public MergeFailedEventHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060009E3 RID: 2531 RVA: 0x0003AB0E File Offset: 0x00038D0E
		public static implicit operator MergeFailedEventHandler(Action<Object, MergeFailedEventArgs> A_0)
		{
			return DelegateSupport.ConvertDelegate<MergeFailedEventHandler>(A_0);
		}

		// Token: 0x060009E4 RID: 2532 RVA: 0x0003AB16 File Offset: 0x00038D16
		public static MergeFailedEventHandler operator +(MergeFailedEventHandler A_0, MergeFailedEventHandler A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<MergeFailedEventHandler>();
		}

		// Token: 0x060009E5 RID: 2533 RVA: 0x0003AB24 File Offset: 0x00038D24
		public static MergeFailedEventHandler operator -(MergeFailedEventHandler A_0, MergeFailedEventHandler A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<MergeFailedEventHandler>();
			}
			return delegate2;
		}

		// Token: 0x0400084D RID: 2125
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x0400084E RID: 2126
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_MergeFailedEventArgs_0;
	}
}
