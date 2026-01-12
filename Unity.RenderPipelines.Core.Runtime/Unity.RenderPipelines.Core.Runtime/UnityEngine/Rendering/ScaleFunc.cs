using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x02000125 RID: 293
	public sealed class ScaleFunc : MulticastDelegate
	{
		// Token: 0x06000DC4 RID: 3524 RVA: 0x00041B18 File Offset: 0x0003FD18
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 932826, RefRangeEnd = 932830, XrefRangeStart = 932820, XrefRangeEnd = 932826, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ScaleFunc(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ScaleFunc>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScaleFunc.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000DC5 RID: 3525 RVA: 0x00041B90 File Offset: 0x0003FD90
		[CallerCount(0)]
		public unsafe Vector2Int Invoke(Vector2Int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScaleFunc.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Vector2Int_Vector2Int_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000DC6 RID: 3526 RVA: 0x00041BF4 File Offset: 0x0003FDF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 932830, XrefRangeEnd = 932834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IAsyncResult BeginInvoke(Vector2Int size, AsyncCallback callback, Object @object)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScaleFunc.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Vector2Int_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
		}

		// Token: 0x06000DC7 RID: 3527 RVA: 0x00041C8C File Offset: 0x0003FE8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 932834, XrefRangeEnd = 932836, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector2Int EndInvoke(IAsyncResult result)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScaleFunc.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Vector2Int_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000DC8 RID: 3528 RVA: 0x00041CF4 File Offset: 0x0003FEF4
		// Note: this type is marked as 'beforefieldinit'.
		static ScaleFunc()
		{
			Il2CppClassPointerStore<ScaleFunc>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "ScaleFunc");
			ScaleFunc.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScaleFunc>.NativeClassPtr, 100664690);
			ScaleFunc.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Vector2Int_Vector2Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScaleFunc>.NativeClassPtr, 100664691);
			ScaleFunc.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Vector2Int_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScaleFunc>.NativeClassPtr, 100664692);
			ScaleFunc.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Vector2Int_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScaleFunc>.NativeClassPtr, 100664693);
		}

		// Token: 0x06000DC9 RID: 3529 RVA: 0x00010B99 File Offset: 0x0000ED99
		public ScaleFunc(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000DCA RID: 3530 RVA: 0x00041D6A File Offset: 0x0003FF6A
		public static implicit operator ScaleFunc(Func<Vector2Int, Vector2Int> A_0)
		{
			return DelegateSupport.ConvertDelegate<ScaleFunc>(A_0);
		}

		// Token: 0x06000DCB RID: 3531 RVA: 0x00041D72 File Offset: 0x0003FF72
		public static ScaleFunc operator +(ScaleFunc A_0, ScaleFunc A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<ScaleFunc>();
		}

		// Token: 0x06000DCC RID: 3532 RVA: 0x00041D80 File Offset: 0x0003FF80
		public static ScaleFunc operator -(ScaleFunc A_0, ScaleFunc A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<ScaleFunc>();
			}
			return delegate2;
		}

		// Token: 0x04000A0A RID: 2570
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x04000A0B RID: 2571
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Vector2Int_Vector2Int_0;

		// Token: 0x04000A0C RID: 2572
		private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Vector2Int_AsyncCallback_Object_0;

		// Token: 0x04000A0D RID: 2573
		private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Vector2Int_IAsyncResult_0;
	}
}
