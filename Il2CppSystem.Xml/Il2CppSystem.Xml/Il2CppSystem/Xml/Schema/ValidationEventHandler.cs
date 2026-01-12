using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x020001E8 RID: 488
	public sealed class ValidationEventHandler : MulticastDelegate
	{
		// Token: 0x06002591 RID: 9617 RVA: 0x000CBF08 File Offset: 0x000CA108
		[CallerCount(77)]
		[CachedScanResults(RefRangeStart = 20747, RefRangeEnd = 20824, XrefRangeStart = 20747, XrefRangeEnd = 20824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ValidationEventHandler(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ValidationEventHandler>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValidationEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002592 RID: 9618 RVA: 0x000CBF80 File Offset: 0x000CA180
		[CallerCount(0)]
		public unsafe void Invoke(Object sender, ValidationEventArgs e)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValidationEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_ValidationEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002593 RID: 9619 RVA: 0x000CBFF4 File Offset: 0x000CA1F4
		// Note: this type is marked as 'beforefieldinit'.
		static ValidationEventHandler()
		{
			Il2CppClassPointerStore<ValidationEventHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "ValidationEventHandler");
			ValidationEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValidationEventHandler>.NativeClassPtr, 100668310);
			ValidationEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_ValidationEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValidationEventHandler>.NativeClassPtr, 100668311);
		}

		// Token: 0x06002594 RID: 9620 RVA: 0x000116F2 File Offset: 0x0000F8F2
		public ValidationEventHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06002595 RID: 9621 RVA: 0x000CC042 File Offset: 0x000CA242
		public static implicit operator ValidationEventHandler(Action<Object, ValidationEventArgs> A_0)
		{
			return DelegateSupport.ConvertDelegate<ValidationEventHandler>(A_0);
		}

		// Token: 0x06002596 RID: 9622 RVA: 0x000CC04A File Offset: 0x000CA24A
		public static ValidationEventHandler operator +(ValidationEventHandler A_0, ValidationEventHandler A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<ValidationEventHandler>();
		}

		// Token: 0x06002597 RID: 9623 RVA: 0x000CC058 File Offset: 0x000CA258
		public static ValidationEventHandler operator -(ValidationEventHandler A_0, ValidationEventHandler A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<ValidationEventHandler>();
			}
			return delegate2;
		}

		// Token: 0x04001DB1 RID: 7601
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x04001DB2 RID: 7602
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_ValidationEventArgs_0;
	}
}
