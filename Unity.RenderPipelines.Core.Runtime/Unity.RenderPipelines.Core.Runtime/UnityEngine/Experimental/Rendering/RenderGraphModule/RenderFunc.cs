using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	// Token: 0x02000043 RID: 67
	public sealed class RenderFunc<PassData> : MulticastDelegate where PassData : class, new()
	{
		// Token: 0x0600038B RID: 907 RVA: 0x00010870 File Offset: 0x0000EA70
		[CallerCount(77)]
		[CachedScanResults(RefRangeStart = 20747, RefRangeEnd = 20824, XrefRangeStart = 20747, XrefRangeEnd = 20824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RenderFunc(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RenderFunc<PassData>>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderFunc<PassData>.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600038C RID: 908 RVA: 0x000108E8 File Offset: 0x0000EAE8
		[CallerCount(0)]
		public unsafe void Invoke(PassData data, RenderGraphContext renderGraphContext)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(PassData).IsValueType)
				{
					PassData passData = data;
					intPtr = ((passData is string) ? IL2CPP.ManagedStringToIl2Cpp(passData as string) : IL2CPP.Il2CppObjectBaseToPtr(passData as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref data;
				}
				ptr2 = intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(renderGraphContext);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(RenderFunc<PassData>.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_PassData_RenderGraphContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x0600038D RID: 909 RVA: 0x00010998 File Offset: 0x0000EB98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IAsyncResult BeginInvoke(PassData data, RenderGraphContext renderGraphContext, AsyncCallback callback, Object @object)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(PassData).IsValueType)
				{
					PassData passData = data;
					intPtr = ((passData is string) ? IL2CPP.ManagedStringToIl2Cpp(passData as string) : IL2CPP.Il2CppObjectBaseToPtr(passData as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref data;
				}
				ptr2 = intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(renderGraphContext);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(RenderFunc<PassData>.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_PassData_RenderGraphContext_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr2;
			return (intPtr4 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr4) : null;
		}

		// Token: 0x0600038E RID: 910 RVA: 0x00010A8C File Offset: 0x0000EC8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EndInvoke(IAsyncResult result)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderFunc<PassData>.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600038F RID: 911 RVA: 0x00010AE8 File Offset: 0x0000ECE8
		// Note: this type is marked as 'beforefieldinit'.
		static RenderFunc()
		{
			Il2CppClassPointerStore<RenderFunc<PassData>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Experimental.Rendering.RenderGraphModule", "RenderFunc`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<PassData>.NativeClassPtr)) })).TypeHandle.value);
			RenderFunc<PassData>.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderFunc<PassData>>.NativeClassPtr, 100663569);
			RenderFunc<PassData>.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_PassData_RenderGraphContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderFunc<PassData>>.NativeClassPtr, 100663570);
			RenderFunc<PassData>.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_PassData_RenderGraphContext_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderFunc<PassData>>.NativeClassPtr, 100663571);
			RenderFunc<PassData>.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderFunc<PassData>>.NativeClassPtr, 100663572);
		}

		// Token: 0x06000390 RID: 912 RVA: 0x00010B99 File Offset: 0x0000ED99
		public RenderFunc(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000391 RID: 913 RVA: 0x00010BA2 File Offset: 0x0000EDA2
		public static implicit operator RenderFunc<PassData>(Action<PassData, RenderGraphContext> A_0)
		{
			return DelegateSupport.ConvertDelegate<RenderFunc<PassData>>(A_0);
		}

		// Token: 0x06000392 RID: 914 RVA: 0x00010BAA File Offset: 0x0000EDAA
		public static RenderFunc<PassData>operator +(RenderFunc<PassData> A_0, RenderFunc<PassData> A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<RenderFunc<PassData>>();
		}

		// Token: 0x06000393 RID: 915 RVA: 0x00010BB8 File Offset: 0x0000EDB8
		public static RenderFunc<PassData>operator -(RenderFunc<PassData> A_0, RenderFunc<PassData> A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<RenderFunc<PassData>>();
			}
			return delegate2;
		}

		// Token: 0x0400028B RID: 651
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x0400028C RID: 652
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_PassData_RenderGraphContext_0;

		// Token: 0x0400028D RID: 653
		private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_PassData_RenderGraphContext_AsyncCallback_Object_0;

		// Token: 0x0400028E RID: 654
		private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
	}
}
