using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Xml
{
	// Token: 0x02000030 RID: 48
	public sealed class OnRemoveWriter : MulticastDelegate
	{
		// Token: 0x06000311 RID: 785 RVA: 0x000115D0 File Offset: 0x0000F7D0
		[CallerCount(75)]
		[CachedScanResults(RefRangeStart = 325589, RefRangeEnd = 325664, XrefRangeStart = 325589, XrefRangeEnd = 325664, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OnRemoveWriter(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OnRemoveWriter>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OnRemoveWriter.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000312 RID: 786 RVA: 0x00011648 File Offset: 0x0000F848
		[CallerCount(0)]
		public unsafe void Invoke(XmlRawWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OnRemoveWriter.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_XmlRawWriter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000313 RID: 787 RVA: 0x000116A4 File Offset: 0x0000F8A4
		// Note: this type is marked as 'beforefieldinit'.
		static OnRemoveWriter()
		{
			Il2CppClassPointerStore<OnRemoveWriter>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml", "OnRemoveWriter");
			OnRemoveWriter.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OnRemoveWriter>.NativeClassPtr, 100663671);
			OnRemoveWriter.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_XmlRawWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OnRemoveWriter>.NativeClassPtr, 100663672);
		}

		// Token: 0x06000314 RID: 788 RVA: 0x000116F2 File Offset: 0x0000F8F2
		public OnRemoveWriter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000315 RID: 789 RVA: 0x000116FB File Offset: 0x0000F8FB
		public static implicit operator OnRemoveWriter(Action<XmlRawWriter> A_0)
		{
			return DelegateSupport.ConvertDelegate<OnRemoveWriter>(A_0);
		}

		// Token: 0x06000316 RID: 790 RVA: 0x00011703 File Offset: 0x0000F903
		public static OnRemoveWriter operator +(OnRemoveWriter A_0, OnRemoveWriter A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<OnRemoveWriter>();
		}

		// Token: 0x06000317 RID: 791 RVA: 0x00011711 File Offset: 0x0000F911
		public static OnRemoveWriter operator -(OnRemoveWriter A_0, OnRemoveWriter A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<OnRemoveWriter>();
			}
			return delegate2;
		}

		// Token: 0x0400027F RID: 639
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x04000280 RID: 640
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_XmlRawWriter_0;
	}
}
