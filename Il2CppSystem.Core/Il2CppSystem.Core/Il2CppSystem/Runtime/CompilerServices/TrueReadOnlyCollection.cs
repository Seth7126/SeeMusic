using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem.Collections.ObjectModel;

namespace Il2CppSystem.Runtime.CompilerServices
{
	// Token: 0x0200031F RID: 799
	public sealed class TrueReadOnlyCollection<T> : ReadOnlyCollection<T>
	{
		// Token: 0x060019ED RID: 6637 RVA: 0x00091970 File Offset: 0x0008FB70
		[CallerCount(30)]
		[CachedScanResults(RefRangeStart = 636608, RefRangeEnd = 636638, XrefRangeStart = 636608, XrefRangeEnd = 636638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TrueReadOnlyCollection(Il2CppArrayBase<T> list = null)
		{
			if (list == null)
			{
				list = new Il2CppReferenceArray<T>(0L);
			}
			this..ctor(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TrueReadOnlyCollection<T>>.NativeClassPtr));
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrueReadOnlyCollection<T>.NativeMethodInfoPtr__ctor_Public_Void_Il2CppArrayBase_1_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060019EE RID: 6638 RVA: 0x000919E8 File Offset: 0x0008FBE8
		// Note: this type is marked as 'beforefieldinit'.
		static TrueReadOnlyCollection()
		{
			Il2CppClassPointerStore<TrueReadOnlyCollection<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("System.Core.dll", "System.Runtime.CompilerServices", "TrueReadOnlyCollection`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TrueReadOnlyCollection<T>>.NativeClassPtr);
			TrueReadOnlyCollection<T>.NativeMethodInfoPtr__ctor_Public_Void_Il2CppArrayBase_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrueReadOnlyCollection<T>>.NativeClassPtr, 100666476);
		}

		// Token: 0x060019EF RID: 6639 RVA: 0x00091A67 File Offset: 0x0008FC67
		public TrueReadOnlyCollection(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001178 RID: 4472
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppArrayBase_1_T_0;
	}
}
