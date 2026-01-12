using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x0200024F RID: 591
	public sealed class XmlValueGetter : MulticastDelegate
	{
		// Token: 0x06002CC2 RID: 11458 RVA: 0x000EF6AC File Offset: 0x000ED8AC
		[CallerCount(56)]
		[CachedScanResults(RefRangeStart = 517771, RefRangeEnd = 517827, XrefRangeStart = 517771, XrefRangeEnd = 517827, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlValueGetter(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlValueGetter>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlValueGetter.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002CC3 RID: 11459 RVA: 0x000EF724 File Offset: 0x000ED924
		[CallerCount(0)]
		public unsafe Object Invoke()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlValueGetter.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06002CC4 RID: 11460 RVA: 0x000EF77C File Offset: 0x000ED97C
		// Note: this type is marked as 'beforefieldinit'.
		static XmlValueGetter()
		{
			Il2CppClassPointerStore<XmlValueGetter>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "XmlValueGetter");
			XmlValueGetter.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlValueGetter>.NativeClassPtr, 100669188);
			XmlValueGetter.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlValueGetter>.NativeClassPtr, 100669189);
		}

		// Token: 0x06002CC5 RID: 11461 RVA: 0x000116F2 File Offset: 0x0000F8F2
		public XmlValueGetter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06002CC6 RID: 11462 RVA: 0x000EF7CA File Offset: 0x000ED9CA
		public static implicit operator XmlValueGetter(Func<Object> A_0)
		{
			return DelegateSupport.ConvertDelegate<XmlValueGetter>(A_0);
		}

		// Token: 0x06002CC7 RID: 11463 RVA: 0x000EF7D2 File Offset: 0x000ED9D2
		public static XmlValueGetter operator +(XmlValueGetter A_0, XmlValueGetter A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<XmlValueGetter>();
		}

		// Token: 0x06002CC8 RID: 11464 RVA: 0x000EF7E0 File Offset: 0x000ED9E0
		public static XmlValueGetter operator -(XmlValueGetter A_0, XmlValueGetter A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<XmlValueGetter>();
			}
			return delegate2;
		}

		// Token: 0x040022DB RID: 8923
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x040022DC RID: 8924
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Object_0;
	}
}
