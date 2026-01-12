using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;

namespace UnityEngine.Purchasing.Utils
{
	// Token: 0x020000E5 RID: 229
	public class AndroidJavaObjectWrapper : Object
	{
		// Token: 0x1700020D RID: 525
		// (get) Token: 0x06000861 RID: 2145 RVA: 0x000274FC File Offset: 0x000256FC
		public unsafe IDisposable androidJavaObject
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndroidJavaObjectWrapper.NativeMethodInfoPtr_get_androidJavaObject_Private_get_IDisposable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDisposable>(intPtr3) : null;
			}
		}

		// Token: 0x06000862 RID: 2146 RVA: 0x00027554 File Offset: 0x00025754
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AndroidJavaObjectWrapper(AndroidJavaObject obj)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AndroidJavaObjectWrapper>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndroidJavaObjectWrapper.NativeMethodInfoPtr__ctor_Public_Void_AndroidJavaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000863 RID: 2147 RVA: 0x000275B8 File Offset: 0x000257B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069673, XrefRangeEnd = 1069689, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual !!0 Call(string methodName, Il2CppReferenceArray<Object> args = null)
		{
			if (args == null)
			{
				args = new Il2CppReferenceArray<Object>(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(methodName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AndroidJavaObjectWrapper.MethodInfoStoreGeneric_Call_Public_Virtual_Final_New_ReturnType_String_Il2CppReferenceArray_1_Object_0<!!0>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<!!0>(intPtr, false, true);
		}

		// Token: 0x06000864 RID: 2148 RVA: 0x00027649 File Offset: 0x00025849
		public virtual ReturnType Call<ReturnType, ReturnType>(string methodName, params Object[] args)
		{
			return this.Call(methodName, new Il2CppReferenceArray<Object>(args));
		}

		// Token: 0x06000865 RID: 2149 RVA: 0x00027660 File Offset: 0x00025860
		// Note: this type is marked as 'beforefieldinit'.
		static AndroidJavaObjectWrapper()
		{
			Il2CppClassPointerStore<AndroidJavaObjectWrapper>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing.Utils", "AndroidJavaObjectWrapper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AndroidJavaObjectWrapper>.NativeClassPtr);
			AndroidJavaObjectWrapper.NativeFieldInfoPtr_field_Private_IDisposable_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AndroidJavaObjectWrapper>.NativeClassPtr, "<androidJavaObject>k__BackingField");
			AndroidJavaObjectWrapper.NativeMethodInfoPtr_get_androidJavaObject_Private_get_IDisposable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidJavaObjectWrapper>.NativeClassPtr, 100664109);
			AndroidJavaObjectWrapper.NativeMethodInfoPtr__ctor_Public_Void_AndroidJavaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidJavaObjectWrapper>.NativeClassPtr, 100664110);
			AndroidJavaObjectWrapper.NativeMethodInfoPtr_Call_Public_Virtual_Final_New_ReturnType_String_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AndroidJavaObjectWrapper>.NativeClassPtr, 100664111);
		}

		// Token: 0x06000866 RID: 2150 RVA: 0x00002510 File Offset: 0x00000710
		public AndroidJavaObjectWrapper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x06000867 RID: 2151 RVA: 0x000276E0 File Offset: 0x000258E0
		// (set) Token: 0x06000868 RID: 2152 RVA: 0x00027714 File Offset: 0x00025914
		public unsafe IDisposable field_Private_IDisposable_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AndroidJavaObjectWrapper.NativeFieldInfoPtr_field_Private_IDisposable_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDisposable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AndroidJavaObjectWrapper.NativeFieldInfoPtr_field_Private_IDisposable_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000568 RID: 1384
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IDisposable_0;

		// Token: 0x04000569 RID: 1385
		private static readonly IntPtr NativeMethodInfoPtr_get_androidJavaObject_Private_get_IDisposable_0;

		// Token: 0x0400056A RID: 1386
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_AndroidJavaObject_0;

		// Token: 0x0400056B RID: 1387
		private static readonly IntPtr NativeMethodInfoPtr_Call_Public_Virtual_Final_New_ReturnType_String_Il2CppReferenceArray_1_Object_0;

		// Token: 0x020000E6 RID: 230
		private sealed class MethodInfoStoreGeneric_Call_Public_Virtual_Final_New_ReturnType_String_Il2CppReferenceArray_1_Object_0<ReturnType>
		{
			// Token: 0x0400056C RID: 1388
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(AndroidJavaObjectWrapper.NativeMethodInfoPtr_Call_Public_Virtual_Final_New_ReturnType_String_Il2CppReferenceArray_1_Object_0, Il2CppClassPointerStore<AndroidJavaObjectWrapper>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<ReturnType>.NativeClassPtr)) }))));
		}
	}
}
