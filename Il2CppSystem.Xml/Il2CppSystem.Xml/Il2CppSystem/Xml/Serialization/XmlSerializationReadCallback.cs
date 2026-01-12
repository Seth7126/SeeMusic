using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Serialization
{
	// Token: 0x02000124 RID: 292
	public sealed class XmlSerializationReadCallback : MulticastDelegate
	{
		// Token: 0x06001717 RID: 5911 RVA: 0x00080868 File Offset: 0x0007EA68
		[CallerCount(56)]
		[CachedScanResults(RefRangeStart = 517771, RefRangeEnd = 517827, XrefRangeStart = 517765, XrefRangeEnd = 517771, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSerializationReadCallback(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSerializationReadCallback>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReadCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001718 RID: 5912 RVA: 0x000808E0 File Offset: 0x0007EAE0
		[CallerCount(0)]
		public unsafe Object Invoke()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSerializationReadCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06001719 RID: 5913 RVA: 0x00080938 File Offset: 0x0007EB38
		// Note: this type is marked as 'beforefieldinit'.
		static XmlSerializationReadCallback()
		{
			Il2CppClassPointerStore<XmlSerializationReadCallback>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Serialization", "XmlSerializationReadCallback");
			XmlSerializationReadCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReadCallback>.NativeClassPtr, 100666580);
			XmlSerializationReadCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSerializationReadCallback>.NativeClassPtr, 100666581);
		}

		// Token: 0x0600171A RID: 5914 RVA: 0x000116F2 File Offset: 0x0000F8F2
		public XmlSerializationReadCallback(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600171B RID: 5915 RVA: 0x00080986 File Offset: 0x0007EB86
		public static implicit operator XmlSerializationReadCallback(Func<Object> A_0)
		{
			return DelegateSupport.ConvertDelegate<XmlSerializationReadCallback>(A_0);
		}

		// Token: 0x0600171C RID: 5916 RVA: 0x0008098E File Offset: 0x0007EB8E
		public static XmlSerializationReadCallback operator +(XmlSerializationReadCallback A_0, XmlSerializationReadCallback A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<XmlSerializationReadCallback>();
		}

		// Token: 0x0600171D RID: 5917 RVA: 0x0008099C File Offset: 0x0007EB9C
		public static XmlSerializationReadCallback operator -(XmlSerializationReadCallback A_0, XmlSerializationReadCallback A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<XmlSerializationReadCallback>();
			}
			return delegate2;
		}

		// Token: 0x04001325 RID: 4901
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x04001326 RID: 4902
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Object_0;
	}
}
