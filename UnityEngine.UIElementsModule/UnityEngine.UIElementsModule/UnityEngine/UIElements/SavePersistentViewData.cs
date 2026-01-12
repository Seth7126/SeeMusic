using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x0200005C RID: 92
	public sealed class SavePersistentViewData : MulticastDelegate
	{
		// Token: 0x06000400 RID: 1024 RVA: 0x0001438C File Offset: 0x0001258C
		[CallerCount(1182)]
		[CachedScanResults(RefRangeStart = 159423, RefRangeEnd = 160605, XrefRangeStart = 159423, XrefRangeEnd = 160605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SavePersistentViewData(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SavePersistentViewData>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SavePersistentViewData.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x00014404 File Offset: 0x00012604
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Invoke()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SavePersistentViewData.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x00014448 File Offset: 0x00012648
		// Note: this type is marked as 'beforefieldinit'.
		static SavePersistentViewData()
		{
			Il2CppClassPointerStore<SavePersistentViewData>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "SavePersistentViewData");
			SavePersistentViewData.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SavePersistentViewData>.NativeClassPtr, 100663752);
			SavePersistentViewData.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SavePersistentViewData>.NativeClassPtr, 100663753);
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x00002ABA File Offset: 0x00000CBA
		public SavePersistentViewData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x00014496 File Offset: 0x00012696
		public static implicit operator SavePersistentViewData(Action A_0)
		{
			return DelegateSupport.ConvertDelegate<SavePersistentViewData>(A_0);
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x0001449E File Offset: 0x0001269E
		public static SavePersistentViewData operator +(SavePersistentViewData A_0, SavePersistentViewData A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<SavePersistentViewData>();
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x000144AC File Offset: 0x000126AC
		public static SavePersistentViewData operator -(SavePersistentViewData A_0, SavePersistentViewData A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<SavePersistentViewData>();
			}
			return delegate2;
		}

		// Token: 0x040002DE RID: 734
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x040002DF RID: 735
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0;
	}
}
