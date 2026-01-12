using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Xml.Serialization
{
	// Token: 0x020000F6 RID: 246
	public sealed class XmlNodeEventHandler : MulticastDelegate
	{
		// Token: 0x060014E8 RID: 5352 RVA: 0x00076688 File Offset: 0x00074888
		[CallerCount(77)]
		[CachedScanResults(RefRangeStart = 20747, RefRangeEnd = 20824, XrefRangeStart = 20747, XrefRangeEnd = 20824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlNodeEventHandler(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlNodeEventHandler>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060014E9 RID: 5353 RVA: 0x00076700 File Offset: 0x00074900
		[CallerCount(0)]
		public unsafe void Invoke(Object sender, XmlNodeEventArgs e)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_XmlNodeEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060014EA RID: 5354 RVA: 0x00076774 File Offset: 0x00074974
		// Note: this type is marked as 'beforefieldinit'.
		static XmlNodeEventHandler()
		{
			Il2CppClassPointerStore<XmlNodeEventHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Serialization", "XmlNodeEventHandler");
			XmlNodeEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeEventHandler>.NativeClassPtr, 100666350);
			XmlNodeEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_XmlNodeEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeEventHandler>.NativeClassPtr, 100666351);
		}

		// Token: 0x060014EB RID: 5355 RVA: 0x000116F2 File Offset: 0x0000F8F2
		public XmlNodeEventHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060014EC RID: 5356 RVA: 0x000767C2 File Offset: 0x000749C2
		public static implicit operator XmlNodeEventHandler(Action<Object, XmlNodeEventArgs> A_0)
		{
			return DelegateSupport.ConvertDelegate<XmlNodeEventHandler>(A_0);
		}

		// Token: 0x060014ED RID: 5357 RVA: 0x000767CA File Offset: 0x000749CA
		public static XmlNodeEventHandler operator +(XmlNodeEventHandler A_0, XmlNodeEventHandler A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<XmlNodeEventHandler>();
		}

		// Token: 0x060014EE RID: 5358 RVA: 0x000767D8 File Offset: 0x000749D8
		public static XmlNodeEventHandler operator -(XmlNodeEventHandler A_0, XmlNodeEventHandler A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<XmlNodeEventHandler>();
			}
			return delegate2;
		}

		// Token: 0x040011C4 RID: 4548
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x040011C5 RID: 4549
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_XmlNodeEventArgs_0;
	}
}
