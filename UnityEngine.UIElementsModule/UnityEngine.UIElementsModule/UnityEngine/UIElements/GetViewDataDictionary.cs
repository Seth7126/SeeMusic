using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x0200005B RID: 91
	public sealed class GetViewDataDictionary : MulticastDelegate
	{
		// Token: 0x060003F9 RID: 1017 RVA: 0x00014244 File Offset: 0x00012444
		[CallerCount(56)]
		[CachedScanResults(RefRangeStart = 517771, RefRangeEnd = 517827, XrefRangeStart = 517771, XrefRangeEnd = 517827, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GetViewDataDictionary(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GetViewDataDictionary>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GetViewDataDictionary.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x000142BC File Offset: 0x000124BC
		[CallerCount(0)]
		public unsafe ISerializableJsonDictionary Invoke()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GetViewDataDictionary.NativeMethodInfoPtr_Invoke_Public_Virtual_New_ISerializableJsonDictionary_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISerializableJsonDictionary>(intPtr3) : null;
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x00014314 File Offset: 0x00012514
		// Note: this type is marked as 'beforefieldinit'.
		static GetViewDataDictionary()
		{
			Il2CppClassPointerStore<GetViewDataDictionary>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "GetViewDataDictionary");
			GetViewDataDictionary.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GetViewDataDictionary>.NativeClassPtr, 100663750);
			GetViewDataDictionary.NativeMethodInfoPtr_Invoke_Public_Virtual_New_ISerializableJsonDictionary_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GetViewDataDictionary>.NativeClassPtr, 100663751);
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x00002ABA File Offset: 0x00000CBA
		public GetViewDataDictionary(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x00014362 File Offset: 0x00012562
		public static implicit operator GetViewDataDictionary(Func<ISerializableJsonDictionary> A_0)
		{
			return DelegateSupport.ConvertDelegate<GetViewDataDictionary>(A_0);
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x0001436A File Offset: 0x0001256A
		public static GetViewDataDictionary operator +(GetViewDataDictionary A_0, GetViewDataDictionary A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<GetViewDataDictionary>();
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x00014378 File Offset: 0x00012578
		public static GetViewDataDictionary operator -(GetViewDataDictionary A_0, GetViewDataDictionary A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<GetViewDataDictionary>();
			}
			return delegate2;
		}

		// Token: 0x040002DC RID: 732
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x040002DD RID: 733
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_ISerializableJsonDictionary_0;
	}
}
