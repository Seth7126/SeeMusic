using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Xml.Serialization
{
	// Token: 0x020000F4 RID: 244
	public sealed class XmlElementEventHandler : MulticastDelegate
	{
		// Token: 0x060014D4 RID: 5332 RVA: 0x00076224 File Offset: 0x00074424
		[CallerCount(77)]
		[CachedScanResults(RefRangeStart = 20747, RefRangeEnd = 20824, XrefRangeStart = 20747, XrefRangeEnd = 20824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlElementEventHandler(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlElementEventHandler>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlElementEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060014D5 RID: 5333 RVA: 0x0007629C File Offset: 0x0007449C
		[CallerCount(0)]
		public unsafe void Invoke(Object sender, XmlElementEventArgs e)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlElementEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_XmlElementEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060014D6 RID: 5334 RVA: 0x00076310 File Offset: 0x00074510
		// Note: this type is marked as 'beforefieldinit'.
		static XmlElementEventHandler()
		{
			Il2CppClassPointerStore<XmlElementEventHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Serialization", "XmlElementEventHandler");
			XmlElementEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlElementEventHandler>.NativeClassPtr, 100666347);
			XmlElementEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_XmlElementEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlElementEventHandler>.NativeClassPtr, 100666348);
		}

		// Token: 0x060014D7 RID: 5335 RVA: 0x000116F2 File Offset: 0x0000F8F2
		public XmlElementEventHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060014D8 RID: 5336 RVA: 0x0007635E File Offset: 0x0007455E
		public static implicit operator XmlElementEventHandler(Action<Object, XmlElementEventArgs> A_0)
		{
			return DelegateSupport.ConvertDelegate<XmlElementEventHandler>(A_0);
		}

		// Token: 0x060014D9 RID: 5337 RVA: 0x00076366 File Offset: 0x00074566
		public static XmlElementEventHandler operator +(XmlElementEventHandler A_0, XmlElementEventHandler A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<XmlElementEventHandler>();
		}

		// Token: 0x060014DA RID: 5338 RVA: 0x00076374 File Offset: 0x00074574
		public static XmlElementEventHandler operator -(XmlElementEventHandler A_0, XmlElementEventHandler A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<XmlElementEventHandler>();
			}
			return delegate2;
		}

		// Token: 0x040011BC RID: 4540
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x040011BD RID: 4541
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_XmlElementEventArgs_0;
	}
}
