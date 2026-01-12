using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Xml.Serialization
{
	// Token: 0x0200012D RID: 301
	public sealed class XmlSerializationWriteCallback : MulticastDelegate
	{
		// Token: 0x060017FA RID: 6138 RVA: 0x000857AC File Offset: 0x000839AC
		[CallerCount(211)]
		[CachedScanResults(RefRangeStart = 517554, RefRangeEnd = 517765, XrefRangeStart = 517554, XrefRangeEnd = 517765, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSerializationWriteCallback(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSerializationWriteCallback>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationWriteCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060017FB RID: 6139 RVA: 0x00085824 File Offset: 0x00083A24
		[CallerCount(0)]
		public unsafe void Invoke(Object o)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationWriteCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060017FC RID: 6140 RVA: 0x00085880 File Offset: 0x00083A80
		// Note: this type is marked as 'beforefieldinit'.
		static XmlSerializationWriteCallback()
		{
			Il2CppClassPointerStore<XmlSerializationWriteCallback>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Serialization", "XmlSerializationWriteCallback");
			XmlSerializationWriteCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationWriteCallback>.NativeClassPtr, 100666691);
			XmlSerializationWriteCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationWriteCallback>.NativeClassPtr, 100666692);
		}

		// Token: 0x060017FD RID: 6141 RVA: 0x000116F2 File Offset: 0x0000F8F2
		public XmlSerializationWriteCallback(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060017FE RID: 6142 RVA: 0x000858CE File Offset: 0x00083ACE
		public static implicit operator XmlSerializationWriteCallback(Action<Object> A_0)
		{
			return DelegateSupport.ConvertDelegate<XmlSerializationWriteCallback>(A_0);
		}

		// Token: 0x060017FF RID: 6143 RVA: 0x000858D6 File Offset: 0x00083AD6
		public static XmlSerializationWriteCallback operator +(XmlSerializationWriteCallback A_0, XmlSerializationWriteCallback A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<XmlSerializationWriteCallback>();
		}

		// Token: 0x06001800 RID: 6144 RVA: 0x000858E4 File Offset: 0x00083AE4
		public static XmlSerializationWriteCallback operator -(XmlSerializationWriteCallback A_0, XmlSerializationWriteCallback A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<XmlSerializationWriteCallback>();
			}
			return delegate2;
		}

		// Token: 0x040013C3 RID: 5059
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x040013C4 RID: 5060
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_0;
	}
}
