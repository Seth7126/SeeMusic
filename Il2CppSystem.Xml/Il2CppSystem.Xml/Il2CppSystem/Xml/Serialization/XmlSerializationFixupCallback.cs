using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Xml.Serialization
{
	// Token: 0x02000122 RID: 290
	public sealed class XmlSerializationFixupCallback : MulticastDelegate
	{
		// Token: 0x0600170D RID: 5901 RVA: 0x00080698 File Offset: 0x0007E898
		[CallerCount(211)]
		[CachedScanResults(RefRangeStart = 517554, RefRangeEnd = 517765, XrefRangeStart = 517542, XrefRangeEnd = 517554, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSerializationFixupCallback(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSerializationFixupCallback>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationFixupCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600170E RID: 5902 RVA: 0x00080710 File Offset: 0x0007E910
		[CallerCount(0)]
		public unsafe void Invoke(Object fixup)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(fixup);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationFixupCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600170F RID: 5903 RVA: 0x0008076C File Offset: 0x0007E96C
		// Note: this type is marked as 'beforefieldinit'.
		static XmlSerializationFixupCallback()
		{
			Il2CppClassPointerStore<XmlSerializationFixupCallback>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Serialization", "XmlSerializationFixupCallback");
			XmlSerializationFixupCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationFixupCallback>.NativeClassPtr, 100666577);
			XmlSerializationFixupCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationFixupCallback>.NativeClassPtr, 100666578);
		}

		// Token: 0x06001710 RID: 5904 RVA: 0x000116F2 File Offset: 0x0000F8F2
		public XmlSerializationFixupCallback(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06001711 RID: 5905 RVA: 0x000807BA File Offset: 0x0007E9BA
		public static implicit operator XmlSerializationFixupCallback(Action<Object> A_0)
		{
			return DelegateSupport.ConvertDelegate<XmlSerializationFixupCallback>(A_0);
		}

		// Token: 0x06001712 RID: 5906 RVA: 0x000807C2 File Offset: 0x0007E9C2
		public static XmlSerializationFixupCallback operator +(XmlSerializationFixupCallback A_0, XmlSerializationFixupCallback A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<XmlSerializationFixupCallback>();
		}

		// Token: 0x06001713 RID: 5907 RVA: 0x000807D0 File Offset: 0x0007E9D0
		public static XmlSerializationFixupCallback operator -(XmlSerializationFixupCallback A_0, XmlSerializationFixupCallback A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<XmlSerializationFixupCallback>();
			}
			return delegate2;
		}

		// Token: 0x04001322 RID: 4898
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x04001323 RID: 4899
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_0;
	}
}
