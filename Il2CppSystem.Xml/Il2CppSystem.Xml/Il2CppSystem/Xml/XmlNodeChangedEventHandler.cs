using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Xml
{
	// Token: 0x020000A7 RID: 167
	public sealed class XmlNodeChangedEventHandler : MulticastDelegate
	{
		// Token: 0x0600102C RID: 4140 RVA: 0x0005BC58 File Offset: 0x00059E58
		[CallerCount(77)]
		[CachedScanResults(RefRangeStart = 20747, RefRangeEnd = 20824, XrefRangeStart = 20747, XrefRangeEnd = 20824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlNodeChangedEventHandler(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlNodeChangedEventHandler>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeChangedEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600102D RID: 4141 RVA: 0x0005BCD0 File Offset: 0x00059ED0
		[CallerCount(0)]
		public unsafe void Invoke(Object sender, XmlNodeChangedEventArgs e)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeChangedEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_XmlNodeChangedEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600102E RID: 4142 RVA: 0x0005BD44 File Offset: 0x00059F44
		// Note: this type is marked as 'beforefieldinit'.
		static XmlNodeChangedEventHandler()
		{
			Il2CppClassPointerStore<XmlNodeChangedEventHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml", "XmlNodeChangedEventHandler");
			XmlNodeChangedEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeChangedEventHandler>.NativeClassPtr, 100665637);
			XmlNodeChangedEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_XmlNodeChangedEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeChangedEventHandler>.NativeClassPtr, 100665638);
		}

		// Token: 0x0600102F RID: 4143 RVA: 0x000116F2 File Offset: 0x0000F8F2
		public XmlNodeChangedEventHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06001030 RID: 4144 RVA: 0x0005BD92 File Offset: 0x00059F92
		public static implicit operator XmlNodeChangedEventHandler(Action<Object, XmlNodeChangedEventArgs> A_0)
		{
			return DelegateSupport.ConvertDelegate<XmlNodeChangedEventHandler>(A_0);
		}

		// Token: 0x06001031 RID: 4145 RVA: 0x0005BD9A File Offset: 0x00059F9A
		public static XmlNodeChangedEventHandler operator +(XmlNodeChangedEventHandler A_0, XmlNodeChangedEventHandler A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<XmlNodeChangedEventHandler>();
		}

		// Token: 0x06001032 RID: 4146 RVA: 0x0005BDA8 File Offset: 0x00059FA8
		public static XmlNodeChangedEventHandler operator -(XmlNodeChangedEventHandler A_0, XmlNodeChangedEventHandler A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<XmlNodeChangedEventHandler>();
			}
			return delegate2;
		}

		// Token: 0x04000DB1 RID: 3505
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x04000DB2 RID: 3506
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_XmlNodeChangedEventArgs_0;
	}
}
