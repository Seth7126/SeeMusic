using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Xml.Serialization
{
	// Token: 0x02000121 RID: 289
	public sealed class XmlSerializationCollectionFixupCallback : MulticastDelegate
	{
		// Token: 0x06001706 RID: 5894 RVA: 0x00080534 File Offset: 0x0007E734
		[CallerCount(77)]
		[CachedScanResults(RefRangeStart = 20747, RefRangeEnd = 20824, XrefRangeStart = 20747, XrefRangeEnd = 20824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSerializationCollectionFixupCallback(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSerializationCollectionFixupCallback>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationCollectionFixupCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001707 RID: 5895 RVA: 0x000805AC File Offset: 0x0007E7AC
		[CallerCount(0)]
		public unsafe void Invoke(Object collection, Object collectionItems)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(collection);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(collectionItems);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationCollectionFixupCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001708 RID: 5896 RVA: 0x00080620 File Offset: 0x0007E820
		// Note: this type is marked as 'beforefieldinit'.
		static XmlSerializationCollectionFixupCallback()
		{
			Il2CppClassPointerStore<XmlSerializationCollectionFixupCallback>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Serialization", "XmlSerializationCollectionFixupCallback");
			XmlSerializationCollectionFixupCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationCollectionFixupCallback>.NativeClassPtr, 100666575);
			XmlSerializationCollectionFixupCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationCollectionFixupCallback>.NativeClassPtr, 100666576);
		}

		// Token: 0x06001709 RID: 5897 RVA: 0x000116F2 File Offset: 0x0000F8F2
		public XmlSerializationCollectionFixupCallback(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600170A RID: 5898 RVA: 0x0008066E File Offset: 0x0007E86E
		public static implicit operator XmlSerializationCollectionFixupCallback(Action<Object, Object> A_0)
		{
			return DelegateSupport.ConvertDelegate<XmlSerializationCollectionFixupCallback>(A_0);
		}

		// Token: 0x0600170B RID: 5899 RVA: 0x00080676 File Offset: 0x0007E876
		public static XmlSerializationCollectionFixupCallback operator +(XmlSerializationCollectionFixupCallback A_0, XmlSerializationCollectionFixupCallback A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<XmlSerializationCollectionFixupCallback>();
		}

		// Token: 0x0600170C RID: 5900 RVA: 0x00080684 File Offset: 0x0007E884
		public static XmlSerializationCollectionFixupCallback operator -(XmlSerializationCollectionFixupCallback A_0, XmlSerializationCollectionFixupCallback A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<XmlSerializationCollectionFixupCallback>();
			}
			return delegate2;
		}

		// Token: 0x04001320 RID: 4896
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x04001321 RID: 4897
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_Object_0;
	}
}
