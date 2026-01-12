using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Xml.Serialization
{
	// Token: 0x020000F2 RID: 242
	public sealed class XmlAttributeEventHandler : MulticastDelegate
	{
		// Token: 0x060014C0 RID: 5312 RVA: 0x00075DC0 File Offset: 0x00073FC0
		[CallerCount(77)]
		[CachedScanResults(RefRangeStart = 20747, RefRangeEnd = 20824, XrefRangeStart = 20747, XrefRangeEnd = 20824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlAttributeEventHandler(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlAttributeEventHandler>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlAttributeEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060014C1 RID: 5313 RVA: 0x00075E38 File Offset: 0x00074038
		[CallerCount(0)]
		public unsafe void Invoke(Object sender, XmlAttributeEventArgs e)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlAttributeEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_XmlAttributeEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060014C2 RID: 5314 RVA: 0x00075EAC File Offset: 0x000740AC
		// Note: this type is marked as 'beforefieldinit'.
		static XmlAttributeEventHandler()
		{
			Il2CppClassPointerStore<XmlAttributeEventHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Serialization", "XmlAttributeEventHandler");
			XmlAttributeEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlAttributeEventHandler>.NativeClassPtr, 100666344);
			XmlAttributeEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_XmlAttributeEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlAttributeEventHandler>.NativeClassPtr, 100666345);
		}

		// Token: 0x060014C3 RID: 5315 RVA: 0x000116F2 File Offset: 0x0000F8F2
		public XmlAttributeEventHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060014C4 RID: 5316 RVA: 0x00075EFA File Offset: 0x000740FA
		public static implicit operator XmlAttributeEventHandler(Action<Object, XmlAttributeEventArgs> A_0)
		{
			return DelegateSupport.ConvertDelegate<XmlAttributeEventHandler>(A_0);
		}

		// Token: 0x060014C5 RID: 5317 RVA: 0x00075F02 File Offset: 0x00074102
		public static XmlAttributeEventHandler operator +(XmlAttributeEventHandler A_0, XmlAttributeEventHandler A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<XmlAttributeEventHandler>();
		}

		// Token: 0x060014C6 RID: 5318 RVA: 0x00075F10 File Offset: 0x00074110
		public static XmlAttributeEventHandler operator -(XmlAttributeEventHandler A_0, XmlAttributeEventHandler A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<XmlAttributeEventHandler>();
			}
			return delegate2;
		}

		// Token: 0x040011B4 RID: 4532
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x040011B5 RID: 4533
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_XmlAttributeEventArgs_0;
	}
}
